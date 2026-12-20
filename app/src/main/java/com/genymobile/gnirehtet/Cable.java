package tr.usbnet.universal;
import android.app.Activity;
import android.content.Intent;
import android.net.*;
import android.os.Bundle;
public final class Cable extends Activity {
    protected void onCreate(Bundle b){
        super.onCreate(b);
        if(b!=null)return;
        if(GnirehtetService.running()){finish();return;}
        ConnectivityManager cm=getSystemService(ConnectivityManager.class);
        Network n=cm.getActiveNetwork();
        NetworkCapabilities c=n==null?null:cm.getNetworkCapabilities(n);
        if(c!=null && c.hasTransport(NetworkCapabilities.TRANSPORT_VPN)){
            startActivity(new Intent(this,Panel.class));
            finish();return;
        }
        Intent request=VpnService.prepare(this);
        if(request!=null)startActivityForResult(request,4);
        else connect(false);
    }
    private void connect(boolean show){
        GnirehtetService.start(this,new VpnConfiguration());
        if(show)startActivity(new Intent(this,Panel.class));
        finish();
    }
    protected void onActivityResult(int request,int code,Intent data){
        super.onActivityResult(request,code,data);
        if(request==4 && code==RESULT_OK)connect(true);else finish();
    }
}
