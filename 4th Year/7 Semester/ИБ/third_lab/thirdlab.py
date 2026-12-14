# lab3_rsa.py
# Программная реализация RSA без встроенных модулей шифрования

ALPHABET = "ABCDEFGHIJKLMNOPQRSTUVWXYZ"


# ---------- ВСПОМОГАТЕЛЬНЫЕ ФУНКЦИИ ----------

def gcd(a: int, b: int) -> int:
    """НОД двух чисел (алгоритм Евклида)."""
    while b != 0:
        a, b = b, a % b
    return a


def extended_gcd(a: int, b: int):
    """Расширенный алгоритм Евклида.
    Возвращает (g, x, y), где a*x + b*y = g = gcd(a, b)."""
    if b == 0:
        return a, 1, 0
    g, x1, y1 = extended_gcd(b, a % b)
    return g, y1, x1 - (a // b) * y1


def mod_inverse(e: int, phi: int) -> int:
    """Обратный элемент e^(-1) mod phi."""
    g, x, _ = extended_gcd(e, phi)
    if g != 1:
        raise ValueError(f"e={e} не взаимно просто с phi={phi}")
    return x % phi


def is_prime(n: int) -> bool:
    """Проверка простоты (для небольших чисел)."""
    if n < 2:
        return False
    if n % 2 == 0:
        return n == 2
    i = 3
    while i * i <= n:
        if n % i == 0:
            return False
        i += 2
    return True


def choose_e(phi: int) -> int:
    """Выбираем наименьшее e > 1, взаимно простое с phi(n)."""
    e = 3
    while e < phi:
        if gcd(e, phi) == 1:
            return e
        e += 1
    raise ValueError("Не удалось подобрать e")


# ---------- ПРЕОБРАЗОВАНИЕ БУКВ <-> ЧИСЛА ----------

def text_to_blocks(text: str) -> list[int]:
    """A -> 1, B -> 2, ..., Z -> 26 (по методичке)."""
    return [ALPHABET.index(ch.upper()) + 1 for ch in text if ch.upper() in ALPHABET]


def blocks_to_text(blocks: list[int]) -> str:
    """1 -> A, 2 -> B, ..., 26 -> Z."""
    return ''.join(ALPHABET[b - 1] for b in blocks)


# ---------- ГЕНЕРАЦИЯ КЛЮЧЕЙ ----------

def generate_keys(p: int, q: int):
    """Генерирует n, phi(n), e, d."""
    if not (is_prime(p) and is_prime(q)):
        raise ValueError("p и q должны быть простыми")
    if p == q:
        raise ValueError("p и q должны быть различными")

    n = p * q
    phi = (p - 1) * (q - 1)
    e = choose_e(phi)
    d = mod_inverse(e, phi)
    return n, phi, e, d


# ---------- ШИФРОВАНИЕ / РАСШИФРОВКА ----------

def encrypt_blocks(blocks: list[int], e: int, n: int) -> list[int]:
    """C = M^e mod n для каждого блока."""
    result = []
    for m in blocks:
        if m >= n:
            raise ValueError(f"Блок M={m} ≥ n={n}; увеличьте p или q")
        result.append(pow(m, e, n))
    return result


def decrypt_blocks(blocks: list[int], d: int, n: int) -> list[int]:
    """M = C^d mod n для каждого блока."""
    return [pow(c, d, n) for c in blocks]


# ---------- MAIN ----------

if __name__ == '__main__':
    # --- Параметры по варианту №1 ---
    p = 3
    q = 19
    message = "MAGIC"

    print("=" * 55)
    print("ЛАБОРАТОРНАЯ РАБОТА №3 — RSA")
    print("=" * 55)

    # 1. Ключи
    n, phi, e, d = generate_keys(p, q)

    print(f"p = {p}, q = {q}")
    print(f"n = p·q          = {n}")
    print(f"φ(n) = (p−1)(q−1) = {phi}")
    print(f"e (открытая экспонента)  = {e}")
    print(f"d (закрытая экспонента)  = {d}")
    print(f"Проверка (e·d) mod φ(n)  = {(e * d) % phi}")
    print()
    print(f"Открытый ключ : {{e, n}} = {{{e}, {n}}}")
    print(f"Закрытый ключ : {{d, n}} = {{{d}, {n}}}")
    print()

    # 2. Открытый текст -> блоки
    blocks = text_to_blocks(message)
    print(f"Открытое сообщение : {message}")
    print(f"Блоки (A=1..Z=26)  : {blocks}")
    print()

    # 3. Шифрование
    cipher_blocks = encrypt_blocks(blocks, e, n)
    print(f"Шифртекст (блоки)  : {cipher_blocks}")
    print()

    # 4. Расшифровка
    decrypted_blocks = decrypt_blocks(cipher_blocks, d, n)
    print(f"Расшифрованные блоки : {decrypted_blocks}")
    decrypted_text = blocks_to_text(decrypted_blocks)
    print(f"Расшифрованное сообщение : {decrypted_text}")
    print(f"Совпадает с исходным    : {decrypted_text == message.upper()}")