# double_permutation (Шифр двойной перестановки).

ROWS = 5
COLS = 5
SIZE = ROWS * COLS


def pad(text: str, size: int = SIZE, fill: str = '_') -> str:
    """adding the text till the needed length (if the text is less then 25)."""
    if len(text) < size:
        text = text + fill * (size - len(text))
    return text[:size]

# ---------- ШИФРОВАНИЕ / РАСШИФРОВКА ----------

def encrypt(text: str, k1: list[int], k2: list[int]) -> str:
    """Шифрование: запись по K1 (столбцы), чтение по K2 (столбцы)."""
    text = pad(text)
    matrix = [[''] * COLS for _ in range(ROWS)]

    # Запись: идём по столбцам в порядке k1
    idx = 0
    for col in k1:
        c = col - 1
        for r in range(ROWS):
            matrix[r][c] = text[idx]
            idx += 1

    # Считывание: идём по столбцам в порядке k2, сверху вниз
    result = []
    for col in k2:
        c = col - 1
        for r in range(ROWS):
            result.append(matrix[r][c])
    return ''.join(result)


def decrypt(cipher: str, k1: list[int], k2: list[int]) -> str:
    """Расшифровка: запись по K2 (столбцы), чтение по K1 (столбцы)."""
    cipher = pad(cipher)
    matrix = [[''] * COLS for _ in range(ROWS)]

    # Запись шифртекста по K2
    idx = 0
    for col in k2:
        c = col - 1
        for r in range(ROWS):
            matrix[r][c] = cipher[idx]
            idx += 1

    # Считывание по K1
    result = []
    for col in k1:
        c = col - 1
        for r in range(ROWS):
            result.append(matrix[r][c])
    return ''.join(result)


# ---------- ПОСТРОЕНИЕ МАТРИЦ ДЛЯ НАГЛЯДНОСТИ ----------

def build_matrix_from_text(text: str, k1: list[int]) -> list[list[str]]:
    """Матрица после записи открытого текста по K1."""
    text = pad(text)
    matrix = [[''] * COLS for _ in range(ROWS)]
    idx = 0
    for col in k1:
        c = col - 1
        for r in range(ROWS):
            matrix[r][c] = text[idx]
            idx += 1
    return matrix


def build_matrix_from_cipher(cipher: str, k2: list[int]) -> list[list[str]]:
    """Матрица, восстановленная из шифртекста записью по K2.
    Это та же матрица, что и после записи по K1, но в ней уже
    'переставлены' столбцы относительно шифртекста."""
    cipher = pad(cipher)
    matrix = [[''] * COLS for _ in range(ROWS)]
    idx = 0
    for col in k2:
        c = col - 1
        for r in range(ROWS):
            matrix[r][c] = cipher[idx]
            idx += 1
    return matrix


# ---------- ВЫВОД ----------

def print_matrix(matrix, title="", with_headers=True):
    """Красивый вывод матрицы с номерами столбцов и строк."""
    if title:
        print(title)

    if with_headers:
        # шапка: номера столбцов 1..5
        header = '     ' + ' '.join(f'{c + 1:>2}' for c in range(COLS))
        print(header)
        print('    ' + '+' + '---' * COLS + '+')

    for r, row in enumerate(matrix):
        if with_headers:
            line = f'{r + 1:>3} | ' + '  '.join(row)
        else:
            line = ' '.join(row)
        print(line)

    if with_headers:
        print('    ' + '+' + '---' * COLS + '+')
    print()


# ---------- MAIN ----------

if __name__ == '__main__':
    plaintext = "ШИФРОВАНИЕ_ПЕРЕСТАНОВКОЙ_"   # 25 символов
    k1 = [1, 3, 5, 2, 4]
    k2 = [2, 4, 1, 5, 3]

    print("Открытый текст :", plaintext)
    print("K1 =", k1, " K2 =", k2)
    print()

    # --- 1. Матрица после записи по K1 ---
    matrix_plain = build_matrix_from_text(plaintext, k1)
    print_matrix(matrix_plain, "1) Матрица после записи по K1 (исходная):")

    # --- 2. Шифрование ---
    cipher = encrypt(plaintext, k1, k2)
    print("2) Шифртекст (чтение по K2):")
    print("   ", cipher)
    print()

    # --- 3. Матрица, восстановленная из шифртекста (запись по K2) ---
    matrix_cipher = build_matrix_from_cipher(cipher, k2)
    print_matrix(matrix_cipher, "3) Матрица, восстановленная из шифртекста (запись по K2):")

    # --- 4. Расшифровка ---
    decrypted = decrypt(cipher, k1, k2)
    print("4) Расшифровано :", decrypted)
    print("   Совпадает   :", decrypted == plaintext)