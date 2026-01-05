# RC4/XOR key from the malware
RC4_KEY = b"GEMR2VF4LN4UCIN9OSUJI7OGFM5MY1OOF80OG1UPMKTLRRO8FNDJ7LOJZFKL34EV9LNFJ9328D78LD1Z98GHVFT5PZ3AMIZUG8MECIYGYMM3OS9TPYM5U8A44U1UG2LZOJ2N2TU1J0TI33M91GT266AI8ULRSBA8A1LF3S57CZSUL2AAG360GV4TJ"

def decrypt(byte_array):
    key = RC4_KEY
    b = byte_array[-1]
    result = bytearray(len(byte_array) - 1)
    for i in range(len(result)):
        result[len(result) - 1 - i] = byte_array[i] ^ b ^ key[i % len(key)]
    return bytes(result)

# Folder path
folder = [166, 139, 135, 151, 211, 189]
print(decrypt(bytes(folder)))

# Registry key 1
reg1 = [148, 141, 162, 179, 225, 132, 146, 250, 131, 150, 223, 156, 144, 145, 129, 246, 135, 173, 180, 132, 131, 229, 150, 148, 146, 167, 212, 132, 130, 227, 129, 157, 137, 230, 228, 191, 166, 233, 154, 140, 135, 130, 143, 158, 188, 189]
print(decrypt(bytes(reg1)))

# Registry value name
val = [137, 143, 136, 189]
print(decrypt(bytes(val)))

# Registry key 2
reg2 = [148, 141, 162, 179, 235, 142, 141, 230, 131, 131, 249, 169, 142, 129, 135, 246, 147, 154, 187, 171, 134, 239, 128, 149, 151, 128, 240, 181, 184, 226, 157, 155, 136, 247, 232, 164, 142, 226, 141, 159, 130, 131, 170, 173, 156, 152, 157, 225, 149, 154, 174, 171, 254, 151, 157, 132, 136, 137, 149, 152, 195, 213, 189, 185, 197, 166, 167, 189, 184, 215, 189]
print(decrypt(bytes(reg2)))