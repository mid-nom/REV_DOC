from PIL import Image
import struct
import io
def extract_from_resource(file_path):
    """Handle .NET serialized resource"""
    with open(file_path, "rb") as f:
        data = f.read()
    print(f"[*] File size: {len(data)} bytes")
    print(f"[*] First 32 bytes: {data[:32].hex()}")
    print(f"[*] First 32 bytes (ASCII): {data[:32]}")
    # Look for PNG signature
    png_sig = b'\x89PNG\r\n\x1a\n'
    png_pos = data.find(png_sig)
    if png_pos != -1:
        print(f"[+] Found PNG at offset {png_pos}")
        return Image.open(io.BytesIO(data[png_pos:]))
    # Look for BMP signature
    bmp_sig = b'BM'
    bmp_pos = data.find(bmp_sig)
    if bmp_pos != -1:
        print(f"[+] Found BMP at offset {bmp_pos}")
        return Image.open(io.BytesIO(data[bmp_pos:]))
    # Look for JPEG signature
    jpg_sig = b'\xff\xd8\xff'
    jpg_pos = data.find(jpg_sig)
    if jpg_pos != -1:
        print(f"[+] Found JPEG at offset {jpg_pos}")
        return Image.open(io.BytesIO(data[jpg_pos:]))
    # If nothing found, maybe it's already raw pixel data
    print("[-] No image signature found, might be raw data or serialized object")
    return None
def rc4_decrypt(data, key):
    """RC4 decryption"""
    S = list(range(256))
    j = 0
    for i in range(256):
        j = (j + S[i] + key[i % len(key)]) & 255
        S[i], S[j] = S[j], S[i]
    i = j = 0
    result = bytearray()
    for byte in data:
        i = (i + 1) & 255
        j = (j + S[i]) & 255
        S[i], S[j] = S[j], S[i]
        result.append(byte ^ S[(S[i] + S[j]) & 255])
    return bytes(result)
def extract_from_image(img):
    """Extract payload from steganography image"""
    width, height = img.size
    print(f"[*] Image size: {width}x{height}")
    # Extract RGB bytes (bottom-to-top, left-to-right)
    raw_bytes = bytearray()
    for y in range(height - 1, -1, -1):
        for x in range(width):
            pixel = img.getpixel((x, y))
            if isinstance(pixel, int):  # Grayscale
                raw_bytes.append(pixel)
            else:
                r, g, b = pixel[:3]
                raw_bytes.append(b)
                raw_bytes.append(g)
                raw_bytes.append(r)
    # First 4 bytes = payload length
    payload_size = struct.unpack('<I', raw_bytes[:4])[0]
    print(f"[*] Payload size: {payload_size} bytes")
    if payload_size > len(raw_bytes) - 4:
        print(f"[!] Warning: payload size larger than available data")
        payload_size = len(raw_bytes) - 4
    encrypted_payload = bytes(raw_bytes[4:4 + payload_size])
    return encrypted_payload
def main():
    key = b"GEMR2VF4LN4UCIN9OSUJI7OGFM5MY1OOF80OG1UPMKTLRRO8FNDJ7LOJZFKL34EV9LNFJ9328D78LD1Z98GHVFT5PZ3AMIZUG8MECIYGYMM3OS9TPYM5U8A44U1UG2LZOJ2N2TU1J0TI33M91GT266AI8ULRSBA8A1LF3S57CZSUL2AAG360GV4TJ"
    # Try to extract image from resource
    img = extract_from_resource("61.bmp")
    if img is None:
        print("[-] Could not find image in resource")
        return
    # Extract from image
    encrypted = extract_from_image(img)
    # RC4 decrypt
    decrypted = rc4_decrypt(encrypted, key)
    # Save payload
    with open("extracted_payload.bin", "wb") as f:
        f.write(decrypted)
    print(f"[+] Saved decrypted payload to extracted_payload.bin")
    # Check if it's a PE file
    if decrypted[:2] == b'MZ':
        print("[!] Payload is a PE executable!")
        with open("extracted_payload.exe", "wb") as f:
            f.write(decrypted)
    else:
        print(f"[*] First bytes: {decrypted[:16].hex()}")
if __name__ == "__main__":
    main()