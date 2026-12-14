import random

# ============================================================
# CONFIGURATION — CHANGE THESE TO MATCH YOUR VARIANT
# ============================================================
NUM_USERS = 3      # from Таблица 2
NUM_OBJECTS = 3    # from Таблица 2

USER_IDS = ["Ivan", "Sergey", "Boris"]   # must have NUM_USERS entries
ADMIN_ID = "Ivan"                         # admin user

# Objects
OBJECTS = [f"Object{i+1}" for i in range(NUM_OBJECTS)]

# Possible rights
READ = "read"
WRITE = "write"
GRANT = "grant"
ALL_RIGHTS = {READ, WRITE, GRANT}

# ============================================================
# BUILD THE ACCESS MATRIX
# matrix[user_id][object_name] = set of rights
# ============================================================
def build_matrix():
    matrix = {}
    for uid in USER_IDS:
        matrix[uid] = {}
        for obj in OBJECTS:
            if uid == ADMIN_ID:
                # Admin has full rights to every object
                matrix[uid][obj] = set(ALL_RIGHTS)
            else:
                # Random rights: could be none, some, or all
                rights = set()
                for r in ALL_RIGHTS:
                    if random.random() < 0.5:   # 50% chance for each right
                        rights.add(r)
                matrix[uid][obj] = rights
    return matrix

# ============================================================
# HELPERS
# ============================================================
def rights_to_str(rights):
    if not rights:
        return "Запрет"
    if rights == ALL_RIGHTS:
        return "Полные права"
    return ", ".join(sorted(rights))

def print_user_rights(matrix, uid):
    print(f"Перечень Ваших прав:")
    for obj in OBJECTS:
        print(f"  {obj}: {rights_to_str(matrix[uid][obj])}")

def find_object(name):
    """Allow user to enter object by name or by number (1-based)."""
    if name.isdigit():
        idx = int(name) - 1
        if 0 <= idx < len(OBJECTS):
            return OBJECTS[idx]
        return None
    if name in OBJECTS:
        return name
    return None

def find_user(name):
    return name if name in USER_IDS else None

# ============================================================
# MAIN INTERACTIVE LOOP
# ============================================================
def main():
    matrix = build_matrix()

    print("=== Дискреционная модель политики безопасности ===")
    print(f"Пользователи: {', '.join(USER_IDS)}")
    print(f"Объекты: {', '.join(OBJECTS)}")
    print()

    while True:
        # --- Identification ---
        uid = input("User: ").strip()
        if uid == "":
            continue
        if uid not in USER_IDS:
            print("Идентификация не пройдена. Пользователь не найден.\n")
            continue

        print("Идентификация прошла успешно, добро пожаловать в систему")
        print_user_rights(matrix, uid)
        print("Жду ваших указаний > ", end="")

        # --- Command loop for this user ---
        while True:
            command = input().strip().lower()

            if command == "quit":
                print(f"Работа пользователя {uid} завершена. До свидания.\n")
                break

            elif command in ("read", "write"):
                obj_input = input("Над каким объектом производится операция? ").strip()
                obj = find_object(obj_input)
                if obj is None:
                    print("Объект не найден.")
                elif command in matrix[uid][obj]:
                    print("Операция прошла успешно")
                else:
                    print("Отказ в выполнении операции. У Вас нет прав для ее осуществления")

            elif command == "grant":
                obj_input = input("Право на какой объект передается? ").strip()
                obj = find_object(obj_input)
                if obj is None:
                    print("Объект не найден.")
                    print("Жду ваших указаний > ", end="")
                    continue

                # The granting user must have the grant right on that object
                if GRANT not in matrix[uid][obj]:
                    print("Отказ в выполнении операции. У Вас нет прав для ее осуществления")
                    print("Жду ваших указаний > ", end="")
                    continue

                right_input = input("Какое право передается? ").strip().lower()
                if right_input not in ALL_RIGHTS:
                    print("Неизвестное право.")
                    print("Жду ваших указаний > ", end="")
                    continue

                target_input = input("Какому пользователю передается право? ").strip()
                target = find_user(target_input)
                if target is None:
                    print("Пользователь не найден.")
                    print("Жду ваших указаний > ", end="")
                    continue

                # The grantor must actually have the right they are granting
                if right_input not in matrix[uid][obj]:
                    print("Отказ: Вы не обладаете этим правом на данный объект.")
                else:
                    matrix[target][obj].add(right_input)
                    print("Операция прошла успешно")
                    print(f"  {target} теперь имеет право '{right_input}' на {obj}")

            else:
                print("Неизвестная команда. Доступны: read, write, grant, quit")

            print("Жду ваших указаний > ", end="")


if __name__ == "__main__":
    main()