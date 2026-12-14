# Шифр Виженера (vigenere)

ALPHABET = "ABCDEFGHIJKLMNOPQRSTUVWXYZ"
N = len(ALPHABET)


def clean(text: str) -> str:
    """Оставляем только латинские буквы, приводим к верхнему регистру."""
    return ''.join(ch.upper() for ch in text if ch.upper() in ALPHABET)


def extend_key(key: str, length: int) -> str:
    """Циклически повторяем ключ до нужной длины."""
    if not key:
        raise ValueError("Ключ не может быть пустым")
    return (key * (length // len(key) + 1))[:length]


def vigenere_encrypt(text: str, key: str) -> str:
    """Шифрование Виженера: Cj = (Mj + Kj) mod N."""
    text = clean(text)
    key = clean(key)
    key_stream = extend_key(key, len(text))

    result = []
    for m_ch, k_ch in zip(text, key_stream):
        m = ord(m_ch) - ord('A')
        k = ord(k_ch) - ord('A')
        c = (m + k) % N
        result.append(ALPHABET[c])
    return ''.join(result)


def vigenere_decrypt(cipher: str, key: str) -> str:
    """Расшифровка: Mj = (Cj - Kj + N) mod N."""
    cipher = clean(cipher)
    key = clean(key)
    key_stream = extend_key(key, len(cipher))

    result = []
    for c_ch, k_ch in zip(cipher, key_stream):
        c = ord(c_ch) - ord('A')
        k = ord(k_ch) - ord('A')
        m = (c - k + N) % N
        result.append(ALPHABET[m])
    return ''.join(result)


def show_key_stream(text: str, key: str) -> str:
    """Ключ, растянутый до длины текста (для наглядности)."""
    return extend_key(clean(key), len(clean(text)))


if __name__ == '__main__':
    plaintext = "SHIFROVANIE"
    key = "ah"

    print("Открытый текст :", plaintext)
    print("Ключ           :", key)
    print("Ключ (поток)   :", show_key_stream(plaintext, key))
    print()

    cipher = vigenere_encrypt(plaintext, key)
    print("Шифртекст      :", cipher)
    print()

    decrypted = vigenere_decrypt(cipher, key)
    print("Расшифровано   :", decrypted)
    print("Совпадает      :", decrypted == clean(plaintext))