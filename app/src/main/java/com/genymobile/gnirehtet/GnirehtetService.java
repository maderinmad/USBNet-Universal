// Modified for USBNet Deneme (2026): separate package, VPN settings and local controls.
/*
 * Copyright (C) 2017 Genymobile
 *
 * Licensed under the Apache License, Version 2.0 (the "License");
 * you may not use this file except in compliance with the License.
 * You may obtain a copy of the License at
 *
 *     http://www.apache.org/licenses/LICENSE-2.0
 *
 * Unless required by applicable law or agreed to in writing, software
 * distributed under the License is distributed on an "AS IS" BASIS,
 * WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
 * See the License for the specific language governing permissions and
 * limitations under the License.
 */

package tr.usbnet.universal;

import android.content.Context;
import android.content.Intent;
import android.net.ConnectivityManager;
import android.net.LinkAddress;
import android.net.LinkProperties;
import android.net.Network;
import android.net.VpnService;
import android.os.Build;
import android.os.Handler;
import android.os.Message;
import android.os.ParcelFileDescriptor;
import android.util.Log;

import java.io.IOException;
import java.net.InetAddress;
import java.util.List;

public class GnirehtetService extends VpnService {

    public static final boolean VERBOSE = false;

    private static final String ACTION_START_VPN = "tr.usbnet.universal.START_VPN";
    private static final String ACTION_CLOSE_VPN = "tr.usbnet.universal.CLOSE_VPN";
    private static final String EXTRA_VPN_CONFIGURATION = "vpnConfiguration";

    private static final String TAG = GnirehtetService.class.getSimpleName();

    private static final InetAddress VPN_ADDRESS = Net.toInetAddress(new byte[] {10, 0, 0, 2});
    // magic value: higher (like 0x8000 or 0xffff) or lower (like 1500) values show poorer performances
    private static final int MTU = 1500;

    private final Notifier notifier = new Notifier(this);
    private final Handler handler = new RelayTunnelConnectionStateHandler(this);

    private ParcelFileDescriptor vpnInterface = null;
    private Forwarder forwarder;
    // USBNet 5: automated, delayed form of the original Gnirehtet compatibility call.
    // Access only on the main thread, never via an exported intent.
    private static GnirehtetService current;
    private boolean relayReady, legacy;
    static boolean running(){return current!=null && current.isRunning();}
    private final Runnable timeout=()->{if(!relayReady && current==this) stopSelf();};
    private int checks;
    private final Runnable compat=new Runnable(){
        public void run(){
            if(current!=GnirehtetService.this || !relayReady || legacy ||
                !getSharedPreferences("usb",0).getBoolean("auto",true))return;
            changeLegacy(true);
            // Modern devices can ignore an accepted underlying-network update.
            if (Build.VERSION.SDK_INT>=33 && legacy) {
                handler.postDelayed(()->{
                    if (current!=GnirehtetService.this || !legacy || !relayReady) return;
                    if(getSystemService(ConnectivityManager.class).getActiveNetworkInfo()==null) {
                        changeLegacy(false);
                        if(++checks<3)handler.postDelayed(compat,5000);
                    }
                },2500);
            }
            if(!legacy)handler.postDelayed(this,Build.VERSION.SDK_INT>=33?5000:8000);
        }
    };
    static void setAuto(boolean on){
        if(!running())return;
        current.handler.removeCallbacks(current.compat);
        if(on)current.handler.post(current.compat);
        else if(enabled())changeLegacy(false);
    }
    private void relayChanged(boolean ready){
        if(relayReady==ready)return;
        relayReady=ready;
        handler.removeCallbacks(timeout);handler.removeCallbacks(compat);
        if(ready){checks=0;handler.postDelayed(compat,Build.VERSION.SDK_INT>=33?3000:1500);}
        else{
            if(enabled())changeLegacy(false);
            handler.postDelayed(timeout,35000);
        }
    }
    static boolean enabled() { return current!=null && current.legacy; }
    static boolean connected() { return current!=null && current.relayReady; }
    static String changeLegacy(boolean enable) {
        GnirehtetService s=current;
        if(s==null || !s.isRunning()) return "Önce VPN’i başlat.";
        try {
            Network[] list=null;
            if(enable) {
                if(!s.relayReady) return "USB bağlantısı hazır değil. Bilgisayarda aktarımı kontrol et.";
                ConnectivityManager cm=s.getSystemService(ConnectivityManager.class);
                Network n=cm.getActiveNetwork();
                if(n==null) return "Etkin VPN bulunamadı.";
                android.net.NetworkCapabilities c=cm.getNetworkCapabilities(n);
                LinkProperties lp=cm.getLinkProperties(n);
                if(c==null || !c.hasTransport(android.net.NetworkCapabilities.TRANSPORT_VPN)
                   || !c.hasCapability(android.net.NetworkCapabilities.NET_CAPABILITY_VALIDATED)
                   || lp==null || !lp.getLinkAddresses().stream().anyMatch(a->VPN_ADDRESS.equals(a.getAddress())))
                    return "VPN henüz doğrulanmadı. 5 saniye sonra tekrar dene.";
                if(cm.getActiveNetworkInfo()!=null) return "Eski ağ sorgusu zaten yanıt veriyor. Ayar değiştirilmedi.";
                list=new Network[]{n};
            }
            if(!s.setUnderlyingNetworks(list)) return "Android isteği reddetti.";
            s.legacy=enable;
            return enable?"Bildirim gönderildi.":"Varsayılan ayara dönüldü.";
        } catch(RuntimeException e) {return "Android hatası: "+e.getClass().getSimpleName();}
    }

    public static void start(Context context, VpnConfiguration config) {
        Intent intent = new Intent(context, GnirehtetService.class);
        intent.setAction(ACTION_START_VPN);
        intent.putExtra(GnirehtetService.EXTRA_VPN_CONFIGURATION, config);
        if (Build.VERSION.SDK_INT >= Build.VERSION_CODES.O) {
            context.startForegroundService(intent);
        } else {
            context.startService(intent);
        }
    }

    public static void stop(Context context) {
        if (Build.VERSION.SDK_INT >= Build.VERSION_CODES.O) {
            context.startForegroundService(createStopIntent(context));
        } else {
            context.startService(createStopIntent(context));
        }
    }

    static Intent createStopIntent(Context context) {
        Intent intent = new Intent(context, GnirehtetService.class);
        intent.setAction(ACTION_CLOSE_VPN);
        return intent;
    }

    @Override
    public int onStartCommand(Intent intent, int flags, int startId) {
        if (intent == null) return START_NOT_STICKY;
        String action = intent.getAction();
        Log.d(TAG, "Received request " + action);
        if (ACTION_START_VPN.equals(action)) {
            if (isRunning()) {
                Log.d(TAG, "VPN already running, ignore START request");
            } else {
                VpnConfiguration config = intent.getParcelableExtra(EXTRA_VPN_CONFIGURATION);
                if (config == null) {
                    config = new VpnConfiguration();
                }
                startVpn(config);
            }
        } else if (ACTION_CLOSE_VPN.equals(action)) {
            close();
            stopSelf();
        }
        return START_NOT_STICKY;
    }

    private boolean isRunning() {
        return vpnInterface != null;
    }

    private void startVpn(VpnConfiguration config) {
        notifier.start();
        if (setupVpn(config)) {
            startForwarding();
        } else {
            notifier.stop(); stopSelf();
        }
    }

    @SuppressWarnings("checkstyle:MagicNumber")
    private boolean setupVpn(VpnConfiguration config) {
        Builder builder = new Builder();
        builder.setMetered(false);
        if (getSharedPreferences("usb",0).getBoolean("focus",false)) {
            try {
                builder.addAllowedApplication(getPackageName());
            } catch (android.content.pm.PackageManager.NameNotFoundException e) {
                return false;
            }
            for (String pkg : new String[]{"com.android.vending","com.google.android.gms",
                    "com.google.android.gsf","com.android.providers.downloads",
                    "com.google.android.youtube","com.google.android.apps.youtube.music",
                    "com.android.chrome","com.google.android.trichromelibrary",
                    "com.google.android.webview","com.google.android.packageinstaller",
                    "com.android.packageinstaller","com.android.providers.downloads.ui"}) {
                try { builder.addAllowedApplication(pkg); }
                catch (android.content.pm.PackageManager.NameNotFoundException missing) {
                    Log.i(TAG, "Optional package absent: " + pkg);
                }
            }
        }
        builder.addAddress(VPN_ADDRESS, 32);
        builder.setSession(getString(R.string.app_name));

        CIDR[] routes = config.getRoutes();
        if (routes.length == 0) {
            // no routes defined, redirect the whole network traffic
            builder.addRoute("0.0.0.0", 0);
        } else {
            for (CIDR route : routes) {
                builder.addRoute(route.getAddress(), route.getPrefixLength());
            }
        }

        InetAddress[] dnsServers = config.getDnsServers();
        if (dnsServers.length == 0) {
            // no DNS server defined, use Google DNS
            builder.addDnsServer("8.8.8.8");
        } else {
            for (InetAddress dnsServer : dnsServers) {
                builder.addDnsServer(dnsServer);
            }
        }

        // non-blocking by default, but FileChannel is not selectable, that's stupid!
        // so switch to synchronous I/O to avoid polling
        builder.setBlocking(true);
        builder.setMtu(MTU);

        vpnInterface = builder.establish();
        if (vpnInterface == null) {
            Log.w(TAG, "VPN starting failed, please retry");
            // establish() may return null if the application is not prepared or is revoked
            return false;
        }

        return true;
    }

    private void startForwarding() {
        Forwarder.down.set(0);Forwarder.up.set(0);
        current=this;
        handler.postDelayed(timeout,35000);
        forwarder = new Forwarder(this, vpnInterface.getFileDescriptor(), new RelayTunnelListener(handler));
        forwarder.forward();
    }

    @Override public void onDestroy() { close(); super.onDestroy(); }
    @Override public void onRevoke() { stopSelf(); }
    private void close() {
        if (!isRunning()) {
            // already closed
            return;
        }

        handler.removeCallbacksAndMessages(null);
        if(current==this)current=null;
        notifier.stop();

        try {
            forwarder.stop();
            forwarder = null;
            vpnInterface.close();
            vpnInterface = null;
        } catch (IOException e) {
            Log.w(TAG, "Cannot close VPN file descriptor", e);
        }
    }


    private static final class RelayTunnelConnectionStateHandler extends Handler {

        private final GnirehtetService vpnService;

        private RelayTunnelConnectionStateHandler(GnirehtetService vpnService) {
            this.vpnService = vpnService;
        }

        @Override
        public void handleMessage(Message message) {
            if (!vpnService.isRunning()) {
                // if the VPN is not running anymore, ignore obsolete events
                return;
            }
            switch (message.what) {
                case RelayTunnelListener.MSG_RELAY_TUNNEL_CONNECTED:
                    Log.d(TAG, "Relay tunnel connected");
                    vpnService.relayChanged(true);
                    vpnService.notifier.setFailure(false);
                    break;
                case RelayTunnelListener.MSG_RELAY_TUNNEL_DISCONNECTED:
                    Log.d(TAG, "Relay tunnel disconnected");
                    vpnService.relayChanged(false);

                    vpnService.notifier.setFailure(true);
                    break;
                default:
            }
        }
    }
}
