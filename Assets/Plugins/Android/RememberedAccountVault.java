package com.nro.security;

import android.content.Context;
import android.content.SharedPreferences;
import android.security.keystore.KeyGenParameterSpec;
import android.security.keystore.KeyProperties;
import android.util.Base64;
import java.nio.charset.StandardCharsets;
import java.security.KeyStore;
import javax.crypto.Cipher;
import javax.crypto.KeyGenerator;
import javax.crypto.SecretKey;
import javax.crypto.spec.GCMParameterSpec;

@android.annotation.TargetApi(23)
public final class RememberedAccountVault {
    private static final String ALIAS = "nro.remembered.login.v1";
    private RememberedAccountVault() {}

    public static boolean supported() { return android.os.Build.VERSION.SDK_INT >= 23; }

    private static SharedPreferences prefs(Context context) {
        return context.getSharedPreferences(ALIAS, Context.MODE_PRIVATE);
    }

    private static SecretKey key() throws Exception {
        KeyStore store = KeyStore.getInstance("AndroidKeyStore");
        store.load(null);
        SecretKey existing = (SecretKey) store.getKey(ALIAS, null);
        if (existing != null) return existing;
        KeyGenerator generator = KeyGenerator.getInstance(KeyProperties.KEY_ALGORITHM_AES, "AndroidKeyStore");
        generator.init(new KeyGenParameterSpec.Builder(ALIAS,
                KeyProperties.PURPOSE_ENCRYPT | KeyProperties.PURPOSE_DECRYPT)
                .setBlockModes(KeyProperties.BLOCK_MODE_GCM)
                .setEncryptionPaddings(KeyProperties.ENCRYPTION_PADDING_NONE).build());
        return generator.generateKey();
    }

    public static synchronized boolean write(Context context, String id, String token) {
        try {
            Cipher cipher = Cipher.getInstance("AES/GCM/NoPadding");
            cipher.init(Cipher.ENCRYPT_MODE, key());
            cipher.updateAAD(id.getBytes(StandardCharsets.US_ASCII));
            byte[] data = cipher.doFinal(token.getBytes(StandardCharsets.US_ASCII));
            String encoded = Base64.encodeToString(cipher.getIV(), Base64.NO_WRAP) + ":"
                    + Base64.encodeToString(data, Base64.NO_WRAP);
            return prefs(context).edit().putString(id, encoded).commit();
        } catch (Exception e) {
            return false;
        }
    }

    public static synchronized String read(Context context, String id) {
        String value = prefs(context).getString(id, null);
        if (value == null) return null;
        try {
            String[] fields = value.split(":", 2);
            Cipher cipher = Cipher.getInstance("AES/GCM/NoPadding");
            cipher.init(Cipher.DECRYPT_MODE, key(), new GCMParameterSpec(128, Base64.decode(fields[0], Base64.NO_WRAP)));
            cipher.updateAAD(id.getBytes(StandardCharsets.US_ASCII));
            return new String(cipher.doFinal(Base64.decode(fields[1], Base64.NO_WRAP)), StandardCharsets.US_ASCII);
        } catch (Exception e) {
            return null;
        }
    }

    public static boolean remove(Context context, String id) {
        return prefs(context).edit().remove(id).commit();
    }
}
