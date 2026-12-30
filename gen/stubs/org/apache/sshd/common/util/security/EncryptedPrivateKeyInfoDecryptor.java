package org.apache.sshd.common.util.security;

import java.security.GeneralSecurityException;

/** Written in C#, over BouncyCastle. */
final class EncryptedPrivateKeyInfoDecryptor implements Decryptor {
    static final EncryptedPrivateKeyInfoDecryptor INSTANCE = new EncryptedPrivateKeyInfoDecryptor();

    @Override
    public native byte[] decrypt(byte[] encrypted, char[] password) throws GeneralSecurityException;
}
