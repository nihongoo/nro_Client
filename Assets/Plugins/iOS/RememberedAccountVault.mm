#import <Foundation/Foundation.h>
#import <Security/Security.h>
#include <stdlib.h>
#include <string.h>

static NSDictionary *accountQuery(const char *key) {
    return @{(__bridge id)kSecClass: (__bridge id)kSecClassGenericPassword,
             (__bridge id)kSecAttrService: @"nro.remembered.login.v1",
             (__bridge id)kSecAttrAccount: [NSString stringWithUTF8String:key]};
}

extern "C" int NroAccountWrite(const char *key, const char *token) {
    NSDictionary *query = accountQuery(key);
    NSData *data = [[NSString stringWithUTF8String:token] dataUsingEncoding:NSASCIIStringEncoding];
    NSDictionary *value = @{(__bridge id)kSecValueData: data};
    OSStatus status = SecItemUpdate((__bridge CFDictionaryRef)query, (__bridge CFDictionaryRef)value);
    if (status == errSecItemNotFound) {
        NSMutableDictionary *item = [query mutableCopy];
        [item addEntriesFromDictionary:value];
        item[(__bridge id)kSecAttrAccessible] = (__bridge id)kSecAttrAccessibleWhenUnlockedThisDeviceOnly;
        status = SecItemAdd((__bridge CFDictionaryRef)item, NULL);
    }
    return status == errSecSuccess;
}

extern "C" char *NroAccountRead(const char *key) {
    NSMutableDictionary *query = [accountQuery(key) mutableCopy];
    query[(__bridge id)kSecReturnData] = @YES;
    CFTypeRef result = NULL;
    if (SecItemCopyMatching((__bridge CFDictionaryRef)query, &result) != errSecSuccess) return NULL;
    NSData *data = (__bridge NSData *)result;
    NSString *token = [[NSString alloc] initWithData:data encoding:NSASCIIStringEncoding];
    char *copy = token == nil ? NULL : strdup(token.UTF8String);
    CFRelease(result);
    return copy;
}

extern "C" int NroAccountRemove(const char *key) {
    OSStatus status = SecItemDelete((__bridge CFDictionaryRef)accountQuery(key));
    return status == errSecSuccess || status == errSecItemNotFound;
}

extern "C" void NroAccountFree(void *value) { free(value); }
