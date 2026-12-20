package tr.usbnet.universal;
import android.content.Context;
final class Lang {
    static boolean en(Context c) {
        return c.getSharedPreferences("usb",0).getBoolean("en",!"tr".equals(java.util.Locale.getDefault().getLanguage()));
    }
}
