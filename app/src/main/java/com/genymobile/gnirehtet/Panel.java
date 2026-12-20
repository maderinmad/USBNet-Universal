package tr.usbnet.universal;
import android.app.Activity;
import android.content.*;
import android.net.*;
import android.os.*;
import android.widget.*;
import android.graphics.*;
import android.graphics.drawable.GradientDrawable;
import android.view.*;
import java.net.*;
import java.util.concurrent.atomic.AtomicBoolean;

public final class Panel extends Activity {
    private static final int ink=0xff112e40, mint=0xff64e8bc, teal=0xff056354, muted=0xff506575;
    private boolean en;
    private String tr(String tur,String eng){return en?eng:tur;}
    private ConnectivityManager manager;
    private SharedPreferences prefs;
    private final AtomicBoolean busy=new AtomicBoolean();
    private LinearLayout layout;
    private TextView result,status,legacy,down,up,total;
    private Button main;
    private Switch focus,automatic;
    private Graph graph;
    private long prior,time,out;
    private int dp(int a){return Math.round(a*getResources().getDisplayMetrics().density);}
    private GradientDrawable bg(int color,int r){
        GradientDrawable g=new GradientDrawable();g.setColor(color);g.setCornerRadius(dp(r));return g;
    }
    private LinearLayout group(LinearLayout parent,boolean row,int fill,int space){
        LinearLayout l=new LinearLayout(this);l.setOrientation(row?0:1);
        int p=dp(space);l.setPadding(p,p,p,p);
        if(fill!=0)l.setBackground(bg(fill,22));
        LinearLayout.LayoutParams lp=new LinearLayout.LayoutParams(-1,-2);
        if(parent.getOrientation()==0){lp.width=0;lp.weight=1;}
        if(fill!=0)lp.topMargin=dp(12);
        parent.addView(l,lp);return l;
    }
    private TextView label(LinearLayout l,String text,int size,int color){
        TextView t=new TextView(this);t.setText(text);t.setTextColor(color);t.setTextSize(size);
        t.setPadding(0,dp(3),0,dp(3));t.setTypeface(Typeface.create("sans-serif-medium",Typeface.NORMAL));
        l.addView(t);return t;
    }
    private Button button(String text,boolean primary,View.OnClickListener fn){
        Button b=new Button(this);b.setAllCaps(false);b.setText(text);b.setTextSize(16);
        b.setBackground(bg(primary?teal:0xffffffff,16));b.setTextColor(primary?Color.WHITE:teal);
        LinearLayout.LayoutParams lp=new LinearLayout.LayoutParams(-1,-2);lp.topMargin=dp(10);
        b.setMinHeight(dp(52));layout.addView(b,lp);b.setOnClickListener(fn);return b;
    }
    private Switch option(LinearLayout p,String text,String key,boolean def){
        Switch b=new Switch(this);b.setText(text);b.setTextSize(16);b.setTextColor(ink);
        b.setMinHeight(dp(52));b.setChecked(prefs.getBoolean(key,def));
        b.setOnCheckedChangeListener((v,x)->{
            prefs.edit().putBoolean(key,x).apply();
            if(key.equals("auto"))GnirehtetService.setAuto(x);
        });p.addView(b);return b;
    }
    public void onCreate(Bundle b){
        super.onCreate(b);
        manager=getSystemService(ConnectivityManager.class);
        prefs=getSharedPreferences("usb",0);
        en=Lang.en(this);
        getWindow().setStatusBarColor(ink);
        ScrollView root=new ScrollView(this);root.setBackgroundColor(0xffedf3f5);
        layout=new LinearLayout(this);layout.setOrientation(1);
        layout.setPadding(dp(18),dp(17),dp(18),dp(32));root.addView(layout);setContentView(root);
        LinearLayout head=group(layout,true,0,0);
        label(group(head,false,0,0),"USBNet 5",25,ink);
        Button lang=new Button(this);lang.setText(en?"Türkçe":"English");
        lang.setTextColor(teal);lang.setBackground(bg(Color.WHITE,12));lang.setAllCaps(false);
        lang.setOnClickListener(v->{prefs.edit().putBoolean("en",!en).apply();recreate();});
        head.addView(lang,dp(100),dp(45));
        label(layout,Build.MANUFACTURER+"  ·  "+Build.MODEL+"  ·  Android "+Build.VERSION.RELEASE,14,muted);
        LinearLayout card=group(layout,false,ink,18);
        status=label(card,"USB bekleniyor",20,mint);
        legacy=label(card,"",14,0xffd7e4f0);
        graph=new Graph(this);card.addView(graph,-1,dp(74));
        LinearLayout row=group(card,true,0,0);
        LinearLayout a=group(row,false,0,0),z=group(row,false,0,0);
        label(a,tr("↓  İndirme","↓  Download"),14,mint);label(z,tr("↑  Yükleme","↑  Upload"),14,0xff89bcff);
        down=label(a,tr("0 KB/sn","0 KB/s"),19,Color.WHITE);up=label(z,tr("0 KB/sn","0 KB/s"),19,Color.WHITE);
        total=label(card,"",13,0xffb5cdd9);
        main=button(tr("USB bağlantısını başlat","Start USB connection"),true,v->{
            if(GnirehtetService.running()){
                stopService(new Intent(this,GnirehtetService.class));result.setText(tr("Durduruldu. Yeniden başlatmak için USB düğmesini kullan.","Stopped. Tap Start to reconnect."));
            }else{
                Intent i=VpnService.prepare(this);
                if(i==null)start();else startActivityForResult(i,42);
            }
        });
        LinearLayout opts=group(layout,false,Color.WHITE,15);
        automatic=option(opts,tr("Otomatik uyumluluk","Automatic compatibility"),"auto",true);
        focus=option(opts,tr("Google uygulamalarına özel","Google apps only"),"focus",false);
        label(opts, Build.VERSION.SDK_INT>=33?tr("Android 13+  ·  VPN doğrulaması ve bağlantı kontrolü","Android 13+  ·  VPN validation and connection check"):tr("Android 10–12  ·  Klasik uyumluluk","Android 10–12  ·  Classic compatibility"),13,teal);
        if(Build.VERSION.SDK_INT>=33 && checkSelfPermission("android.permission.POST_NOTIFICATIONS")!=0)
            button(tr("Bildirimlere izin ver","Allow notifications"),false,v->requestPermissions(new String[]{"android.permission.POST_NOTIFICATIONS"},51));
        label(opts,tr("Uygulama kapsamını değiştirmek için bağlantıyı durdur. Özel modda diğer uygulamalar varsa başka ağları kullanır.","Stop the connection to change app selection. Other apps may use other networks in restricted mode."),13,muted);
        button(tr("Bağlantıyı test et","Test connection"),false,v->test());
        result=label(layout,tr("Test, Google sunucularına HTTPS istekleri gönderir.","The test sends HTTPS requests to Google servers."),14,muted);
        result.setTextIsSelectable(true);
        button("Google Play",false,v->open("com.android.vending",null));
        button(tr("YouTube Music’i aç","Open YouTube Music"),false,v->open("com.google.android.apps.youtube.music",null));
        button(tr("Music’i Chrome’da aç","Open Music in Chrome"),false,v->open("com.android.chrome","https://music.youtube.com/"));
        label(layout,tr("VPN, IPv4 trafiğini USB ile bilgisayara aktarır. Yalnızca güvendiğin bilgisayarı kullan.","The VPN sends IPv4 traffic to your computer via USB. Only use a trusted computer."),14,muted);
    }
    private final class Graph extends View {
        float[][] data=new float[2][48];Paint paint=new Paint(Paint.ANTI_ALIAS_FLAG);
        Graph(Context c){super(c);}
        void append(float a,float b){
            for(float[] h:data)System.arraycopy(h,1,h,0,47);
            data[0][47]=a;data[1][47]=b;invalidate();
        }
        protected void onDraw(Canvas c){
            float max=1024,w=getWidth()/47f,h=getHeight()-dp(18);
            for(float[] line:data)for(float x:line)max=Math.max(max,x);
            paint.setStrokeWidth(dp(1));paint.setColor(0xff274657);
            for(int j=0;j<=2;j++)c.drawLine(0,dp(9)+h*j/2,getWidth(),dp(9)+h*j/2,paint);
            paint.setStrokeWidth(dp(2));
            for(int j=1;j>=0;j--){
                paint.setColor(j==0?mint:0xff89bcff);
                for(int i=1;i<48;i++)c.drawLine(w*(i-1),dp(9)+h*(1-data[j][i-1]/max),w*i,dp(9)+h*(1-data[j][i]/max),paint);
            }
        }
    }
    private String speed(float v){return v>=1000000?String.format(tr("%.2f MB/sn","%.2f MB/s"),v/1000000):String.format(tr("%.1f KB/sn","%.1f KB/s"),v/1000);}
    private final Runnable tick=new Runnable(){
        public void run(){
            refresh();long now=SystemClock.elapsedRealtime(),a=Forwarder.down.get(),b=Forwarder.up.get();
            float k=time==0||!GnirehtetService.connected()?0:1000f/Math.max(1,now-time);
            float x=k*Math.max(0,a-prior),y=k*Math.max(0,b-out);
            down.setText(speed(x));up.setText(speed(y));graph.append(x,y);
            total.setText(String.format(tr("Oturum   ↓ %.2f MB     ↑ %.2f MB","Session   ↓ %.2f MB     ↑ %.2f MB"),a/1e6,b/1e6));
            prior=a;out=b;time=now;layout.postDelayed(this,1000);
        }
    };
    private void refresh(){
        boolean run=GnirehtetService.running();
        focus.setEnabled(!run);main.setText(run?tr("Bağlantıyı durdur","Disconnect"):tr("USB bağlantısını başlat","Start USB connection"));
        status.setText(GnirehtetService.connected()?tr("●  USB bağlı","●  USB connected"):run?tr("○  Yeniden bağlanıyor","○  Reconnecting"):tr("○  USB bekleniyor","○  Waiting for USB"));
        NetworkInfo old=manager.getActiveNetworkInfo();
        legacy.setText(tr("Uyumluluk  ·  ","Compatibility  ·  ")+(GnirehtetService.enabled()?tr("Açık","On"):automatic.isChecked()?tr("Bekliyor","Waiting"):tr("Kapalı","Off"))+tr("\nAğ  ·  ","\nNetwork  ·  ")+(old==null?tr("Ağ yok","No network"):old.getTypeName()+" / "+old.getState()));
    }
    protected void onResume(){super.onResume();time=0;tick.run();}
    protected void onPause(){layout.removeCallbacks(tick);super.onPause();}
    private void start(){GnirehtetService.start(this,new VpnConfiguration());}
    private void open(String pkg,String url){
        Intent i=url==null?getPackageManager().getLaunchIntentForPackage(pkg):
            new Intent(Intent.ACTION_VIEW,Uri.parse(url)).setPackage(pkg);
        try{if(i!=null){startActivity(i);return;}}catch(ActivityNotFoundException ignored){}
        Toast.makeText(this,tr("Uygulama açılamadı","Cannot open app"),Toast.LENGTH_SHORT).show();
    }
    private Network own(){
        Network n=manager.getActiveNetwork();
        if(n==null)return null;
        NetworkCapabilities cap=manager.getNetworkCapabilities(n);
        LinkProperties lp=manager.getLinkProperties(n);
        if(cap==null || !cap.hasTransport(NetworkCapabilities.TRANSPORT_VPN)
           || lp==null || !lp.getLinkAddresses().stream().anyMatch(a->a.getAddress().getHostAddress().equals("10.0.0.2"))
           || VpnService.prepare(this)!=null)return null;
        return n;
    }
    protected void onActivityResult(int request,int code,Intent data){
        super.onActivityResult(request,code,data);
        if(request==42 && code==RESULT_OK) start();else result.setText(tr("VPN izni verilmedi.","VPN permission denied."));
    }
    private String probe(Network n,String endpoint,boolean normal){
        HttpURLConnection c=null;
        try{
            if(!n.equals(own()))return tr("VPN değişti","VPN changed");
            URL u=new URL("https://"+endpoint);
            c=(HttpURLConnection)(normal?u.openConnection():n.openConnection(u));
            c.setConnectTimeout(5000);c.setReadTimeout(5000);
            c.setInstanceFollowRedirects(false);c.setUseCaches(false);
            return "HTTP "+c.getResponseCode();
        }catch(Exception e){return e.getClass().getSimpleName();}
        finally{if(c!=null)c.disconnect();}
    }
    private String yn(boolean x){return x?tr("Evet","Yes"):tr("Hayır","No");}
    private void test(){
        if(busy.get())return;refresh();
        Network n=own();
        if(n==null){result.setText(tr("Önce VPN’i başlat.","Start the VPN first."));return;}
        NetworkCapabilities cap=manager.getNetworkCapabilities(n);
        if(cap==null)return;
        NetworkInfo old=manager.getActiveNetworkInfo();
        String info=tr("VPN doğrulandı mı? ","VPN validated? ")+yn(cap.hasCapability(NetworkCapabilities.NET_CAPABILITY_VALIDATED))
            +tr("\nSınırsız ağ mı? ","\nUnmetered? ")+yn(cap.hasCapability(NetworkCapabilities.NET_CAPABILITY_NOT_METERED))
            +tr("\nEski Android ağ sorgusu: ","\nLegacy network status: ")+(old==null?tr("Ağ yok","No network"):old.getTypeName()+" / "+old.getState())+"\n";
        result.setText(info+tr("Test sürüyor…","Testing…"));busy.set(true);
        new Thread(()->{
            String text=info+"Music (normal): "+probe(n,"music.youtube.com/",true)
               +"\nMusic (VPN): "+probe(n,"music.youtube.com/",false)
               +"\nPlay (VPN): "+probe(n,"play.google.com/",false)
               +tr("\nİndirme sunucusu: ","\nDownload host: ")+probe(n,"dl.google.com/",false);
            runOnUiThread(()->{busy.set(false);if(!isDestroyed())result.setText(text);});
        }).start();
    }
}
