DROP TABLE IF EXISTS trigger_lab CASCADE;
DROP TABLE IF EXISTS trigger_audit CASCADE;

CREATE TABLE trigger_lab (
    id      integer PRIMARY KEY,
    name    text,
    balance integer
);

CREATE TABLE trigger_audit (
    audit_id    serial PRIMARY KEY,
    table_name  text,
    operation   text,
    row_id      integer,
    old_data    jsonb,
    new_data    jsonb,
    changed_by  text,
    changed_at  timestamptz DEFAULT now()
);

INSERT INTO trigger_lab VALUES
    (1, 'Ali',   100),
    (2, 'Bob',   200),
    (3, 'Carol', 300);



SELECT * FROM trigger_lab;






Server [localhost]:
Database [postgres]: Computer_Courses
Port [5432]:
Username [postgres]:
Password for user postgres:
psql (17.4)
Type "help" for help.

Computer_Courses=# DROP TABLE IF EXISTS trigger_lab CASCADE;
NOTICE:  table "trigger_lab" does not exist, skipping
DROP TABLE
Computer_Courses=# DROP TABLE IF EXISTS trigger_audit CASCADE;
NOTICE:  table "trigger_audit" does not exist, skipping
DROP TABLE
Computer_Courses=#
Computer_Courses=# CREATE TABLE trigger_lab (
Computer_Courses(#     id      integer PRIMARY KEY,
Computer_Courses(#     name    text,
Computer_Courses(#     balance integer
Computer_Courses(# );
CREATE TABLE
Computer_Courses=#
Computer_Courses=# CREATE TABLE trigger_audit (
Computer_Courses(#     audit_id    serial PRIMARY KEY,
Computer_Courses(#     table_name  text,
Computer_Courses(#     operation   text,
Computer_Courses(#     row_id      integer,
Computer_Courses(#     old_data    jsonb,
Computer_Courses(#     new_data    jsonb,
Computer_Courses(#     changed_by  text,
Computer_Courses(#     changed_at  timestamptz DEFAULT now()
Computer_Courses(# );
CREATE TABLE
Computer_Courses=#
Computer_Courses=# INSERT INTO trigger_lab VALUES
Computer_Courses-#     (1, 'Ali',   100),
Computer_Courses-#     (2, 'Bob',   200),
Computer_Courses-#     (3, 'Carol', 300);
INSERT 0 3
Computer_Courses=#
Computer_Courses=# SELECT * FROM trigger_lab;
 id | name  | balance
----+-------+---------
  1 | Ali   |     100
  2 | Bob   |     200
  3 | Carol |     300
(3 rows)


Computer_Courses=# --======================= we are making different kind of triggers ================
Computer_Courses=#
Computer_Courses=#
Computer_Courses=#
Computer_Courses=# --======================= BEFORE INSERT ================
Computer_Courses=#
Computer_Courses=# CREATE OR REPLACE FUNCTION trg_before_insert_check()
Computer_Courses-# RETURNS trigger
Computer_Courses-# LANGUAGE plpgsql
Computer_Courses-# AS $$
Computer_Courses$# BEGIN
Computer_Courses$#     IF NEW.balance < 0 THEN
Computer_Courses$#         RAISE EXCEPTION 'Balance cannot be negative: %', NEW.balance;
Computer_Courses$#     END IF;
Computer_Courses$#
Computer_Courses$#     IF NEW.name IS NULL OR trim(NEW.name) = '' THEN
Computer_Courses$#         RAISE EXCEPTION 'Name cannot be empty';
Computer_Courses$#     END IF;
Computer_Courses$#
Computer_Courses$#     NEW.name := initcap(trim(NEW.name));
Computer_Courses$#     RETURN NEW;
Computer_Courses$# END;
Computer_Courses$# $$;
CREATE FUNCTION
Computer_Courses=#
Computer_Courses=# CREATE TRIGGER trg_before_insert
Computer_Courses-# BEFORE INSERT ON trigger_lab
Computer_Courses-# FOR EACH ROW
Computer_Courses-# EXECUTE FUNCTION trg_before_insert_check();
CREATE TRIGGER
Computer_Courses=#
Computer_Courses=#
Computer_Courses=#
Computer_Courses=#
Computer_Courses=# --==================================== we are testing it ====================================
Computer_Courses=#
Computer_Courses=#
Computer_Courses=# -- Successful:
Computer_Courses=# INSERT INTO trigger_lab VALUES (4, '  dave  ', 400);
INSERT 0 1
Computer_Courses=# SELECT * FROM trigger_lab WHERE id = 4;
 id | name | balance
----+------+---------
  4 | Dave |     400
(1 row)


Computer_Courses=#
Computer_Courses=# -- Faild: Balance cannot be negative
Computer_Courses=# INSERT INTO trigger_lab VALUES (5, 'Eve', -10);
ERROR:  Balance cannot be negative: -10
CONTEXT:  PL/pgSQL function trg_before_insert_check() line 4 at RAISE
Computer_Courses=#
Computer_Courses=#
Computer_Courses=#
Computer_Courses=# --==================================== BEFORE UPDATE  ====================================
Computer_Courses=#
Computer_Courses=#
Computer_Courses=#
Computer_Courses=# CREATE OR REPLACE FUNCTION trg_before_update_protect()
Computer_Courses-# RETURNS trigger
Computer_Courses-# LANGUAGE plpgsql
Computer_Courses-# AS $$
Computer_Courses$# BEGIN
Computer_Courses$#     IF OLD.id <> NEW.id THEN
Computer_Courses$#         RAISE EXCEPTION 'Cannot change id from % to %', OLD.id, NEW.id;
Computer_Courses$#     END IF;
Computer_Courses$#
Computer_Courses$#     IF NEW.balance < 0 THEN
Computer_Courses$#         RAISE EXCEPTION 'Balance cannot be negative';
Computer_Courses$#     END IF;
Computer_Courses$#
Computer_Courses$#     RETURN NEW;
Computer_Courses$# END;
Computer_Courses$# $$;
CREATE FUNCTION
Computer_Courses=#
Computer_Courses=# CREATE TRIGGER trg_before_update
Computer_Courses-# BEFORE UPDATE ON trigger_lab
Computer_Courses-# FOR EACH ROW
Computer_Courses-# EXECUTE FUNCTION trg_before_update_protect();
CREATE TRIGGER
Computer_Courses=#
Computer_Courses=#
Computer_Courses=#
Computer_Courses=# --==================================== Testing  ====================================
Computer_Courses=#
Computer_Courses=#
Computer_Courses=# -- Successful
Computer_Courses=# UPDATE trigger_lab SET balance = 150 WHERE id = 1;
UPDATE 1
Computer_Courses=#
Computer_Courses=# -- Faild: Id cannot be changed
Computer_Courses=# UPDATE trigger_lab SET id = 99 WHERE id = 1;
ERROR:  Cannot change id from 1 to 99
CONTEXT:  PL/pgSQL function trg_before_update_protect() line 4 at RAISE
Computer_Courses=#
Computer_Courses=#
Computer_Courses=# --==================================== AFTER INSERT OR UPDATE OR DELETE ====================================
Computer_Courses=#
Computer_Courses=#
Computer_Courses=# CREATE OR REPLACE FUNCTION trg_audit_changes()
Computer_Courses-# RETURNS trigger
Computer_Courses-# LANGUAGE plpgsql
Computer_Courses-# AS $$
Computer_Courses$# BEGIN
Computer_Courses$#     IF TG_OP = 'INSERT' THEN
Computer_Courses$#         INSERT INTO trigger_audit
Computer_Courses$#             (table_name, operation, row_id, old_data, new_data, changed_by)
Computer_Courses$#         VALUES
Computer_Courses$#             (TG_TABLE_NAME, TG_OP, NEW.id, NULL, to_jsonb(NEW), current_user);
Computer_Courses$#         RETURN NEW;
Computer_Courses$#
Computer_Courses$#     ELSIF TG_OP = 'UPDATE' THEN
Computer_Courses$#         INSERT INTO trigger_audit
Computer_Courses$#             (table_name, operation, row_id, old_data, new_data, changed_by)
Computer_Courses$#         VALUES
Computer_Courses$#             (TG_TABLE_NAME, TG_OP, NEW.id, to_jsonb(OLD), to_jsonb(NEW), current_user);
Computer_Courses$#         RETURN NEW;
Computer_Courses$#
Computer_Courses$#     ELSIF TG_OP = 'DELETE' THEN
Computer_Courses$#         INSERT INTO trigger_audit
Computer_Courses$#             (table_name, operation, row_id, old_data, new_data, changed_by)
Computer_Courses$#         VALUES
Computer_Courses$#             (TG_TABLE_NAME, TG_OP, OLD.id, to_jsonb(OLD), NULL, current_user);
Computer_Courses$#         RETURN OLD;
Computer_Courses$#     END IF;
Computer_Courses$#
Computer_Courses$#     RETURN NULL;
Computer_Courses$# END;
Computer_Courses$# $$;
CREATE FUNCTION
Computer_Courses=#
Computer_Courses=# CREATE TRIGGER trg_audit
Computer_Courses-# AFTER INSERT OR UPDATE OR DELETE ON trigger_lab
Computer_Courses-# FOR EACH ROW
Computer_Courses-# EXECUTE FUNCTION trg_audit_changes();
CREATE TRIGGER
Computer_Courses=#
Computer_Courses=#
Computer_Courses=# --==================================== Testing =========================================
Computer_Courses=#
Computer_Courses=#
Computer_Courses=# -- Insert
Computer_Courses=# INSERT INTO trigger_lab VALUES (6, 'Frank', 600);
INSERT 0 1
Computer_Courses=#
Computer_Courses=# -- Update
Computer_Courses=# UPDATE trigger_lab SET balance = 650 WHERE id = 6;
UPDATE 1
Computer_Courses=#
Computer_Courses=# -- Delete
Computer_Courses=# DELETE FROM trigger_lab WHERE id = 6;
DELETE 1
Computer_Courses=#
Computer_Courses=# -- Take a look to Audit
Computer_Courses=# SELECT audit_id, operation, row_id, changed_by,
Computer_Courses-#        old_data->>'balance' AS old_bal,
Computer_Courses-#        new_data->>'balance' AS new_bal,
Computer_Courses-#        changed_at
Computer_Courses-# FROM trigger_audit
Computer_Courses-# WHERE row_id = 6
Computer_Courses-# ORDER BY audit_id;
 audit_id | operation | row_id | changed_by | old_bal | new_bal |          changed_at
----------+-----------+--------+------------+---------+---------+-------------------------------
        1 | INSERT    |      6 | postgres   |         | 600     | 2026-11-10 12:39:42.524854+03
        2 | UPDATE    |      6 | postgres   | 600     | 650     | 2026-11-10 12:39:42.542274+03
        3 | DELETE    |      6 | postgres   | 650     |         | 2026-11-10 12:39:42.549094+03
(3 rows)


Computer_Courses=#
Computer_Courses=# --==================================== AFTER STATEMENT =========================================
Computer_Courses=#
Computer_Courses=# CREATE OR REPLACE FUNCTION trg_after_statement_log()
Computer_Courses-# RETURNS trigger
Computer_Courses-# LANGUAGE plpgsql
Computer_Courses-# AS $$
Computer_Courses$# BEGIN
Computer_Courses$#     RAISE NOTICE 'Statement-level trigger: % on %, by %',
Computer_Courses$#         TG_OP, TG_TABLE_NAME, current_user;
Computer_Courses$#     RETURN NULL;
Computer_Courses$# END;
Computer_Courses$# $$;
CREATE FUNCTION
Computer_Courses=#
Computer_Courses=# CREATE TRIGGER trg_statement_log
Computer_Courses-# AFTER UPDATE ON trigger_lab
Computer_Courses-# FOR EACH STATEMENT
Computer_Courses-# EXECUTE FUNCTION trg_after_statement_log();
CREATE TRIGGER
Computer_Courses=#
Computer_Courses=# --==================================== Testing ================================================
Computer_Courses=#
Computer_Courses=# UPDATE trigger_lab SET balance = balance + 10;
NOTICE:  Statement-level trigger: UPDATE on trigger_lab, by postgres
UPDATE 4
Computer_Courses=# -- NOTICE: Statement-level trigger: UPDATE on trigger_lab, by postgres
Computer_Courses=#
Computer_Courses=#
Computer_Courses=#
Computer_Courses=#
Computer_Courses=# --================= триггеров через системные представления ===============================

Computer_Courses=#
Computer_Courses=# -- Через pg_trigger

Computer_Courses=#
Computer_Courses=# SELECT
Computer_Courses-#     t.tgname        AS trigger_name,
Computer_Courses-#     c.relname       AS table_name,
Computer_Courses-#     p.proname       AS function_name,
Computer_Courses-#     CASE
Computer_Courses-#         WHEN t.tgtype & 2 = 2 THEN 'BEFORE'
Computer_Courses-#         WHEN t.tgtype & 64 = 64 THEN 'INSTEAD OF'
Computer_Courses-#         ELSE 'AFTER'
Computer_Courses-#     END AS timing,
Computer_Courses-#     CASE
Computer_Courses-#         WHEN t.tgtype & 4 = 4 THEN 'INSERT'
Computer_Courses-#         WHEN t.tgtype & 8 = 8 THEN 'DELETE'
Computer_Courses-#         WHEN t.tgtype & 16 = 16 THEN 'UPDATE'
Computer_Courses-#         ELSE 'OTHER'
Computer_Courses-#     END AS event,
Computer_Courses-#     CASE
Computer_Courses-#         WHEN t.tgtype & 1 = 1 THEN 'ROW'
Computer_Courses-#         ELSE 'STATEMENT'
Computer_Courses-#     END AS level
Computer_Courses-# FROM pg_trigger t
Computer_Courses-# JOIN pg_class c ON c.oid = t.tgrelid
Computer_Courses-# JOIN pg_proc p ON p.oid = t.tgfoid
Computer_Courses-# WHERE c.relname IN ('trigger_lab', 'trigger_audit')
Computer_Courses-#   AND NOT t.tgisinternal
Computer_Courses-# ORDER BY c.relname, t.tgname;
   trigger_name    | table_name  |       function_name       | timing | event  |   level
-------------------+-------------+---------------------------+--------+--------+-----------
 trg_audit         | trigger_lab | trg_audit_changes         | AFTER  | INSERT | ROW
 trg_before_insert | trigger_lab | trg_before_insert_check   | BEFORE | INSERT | ROW
 trg_before_update | trigger_lab | trg_before_update_protect | BEFORE | UPDATE | ROW
 trg_statement_log | trigger_lab | trg_after_statement_log   | AFTER  | UPDATE | STATEMENT
(4 rows)


Computer_Courses=#
Computer_Courses=# --========= Через information_schema.triggers

Computer_Courses=#
Computer_Courses=# SELECT trigger_name, event_manipulation, event_object_table, action_timing, action_statement
Computer_Courses-# FROM information_schema.triggers
Computer_Courses-# WHERE event_object_table IN ('trigger_lab', 'trigger_audit')
Computer_Courses-# ORDER BY event_object_table, trigger_name;
   trigger_name    | event_manipulation | event_object_table | action_timing |               action_statement
-------------------+--------------------+--------------------+---------------+----------------------------------------------
 trg_audit         | INSERT             | trigger_lab        | AFTER         | EXECUTE FUNCTION trg_audit_changes()
 trg_audit         | DELETE             | trigger_lab        | AFTER         | EXECUTE FUNCTION trg_audit_changes()
 trg_audit         | UPDATE             | trigger_lab        | AFTER         | EXECUTE FUNCTION trg_audit_changes()
 trg_before_insert | INSERT             | trigger_lab        | BEFORE        | EXECUTE FUNCTION trg_before_insert_check()
 trg_before_update | UPDATE             | trigger_lab        | BEFORE        | EXECUTE FUNCTION trg_before_update_protect()
 trg_statement_log | UPDATE             | trigger_lab        | AFTER         | EXECUTE FUNCTION trg_after_statement_log()
(6 rows)


Computer_Courses=#
Computer_Courses=# --============================= Проверка срабатывания аудита ================================

Computer_Courses=# SELECT * FROM trigger_audit ORDER BY audit_id;
 audit_id | table_name  | operation | row_id |                  old_data                  |                  new_data                  | changed_by |          changed_at
----------+-------------+-----------+--------+--------------------------------------------+--------------------------------------------+------------+-------------------------------
        1 | trigger_lab | INSERT    |      6 |                                            | {"id": 6, "name": "Frank", "balance": 600} | postgres   | 2026-11-10 12:39:42.524854+03
        2 | trigger_lab | UPDATE    |      6 | {"id": 6, "name": "Frank", "balance": 600} | {"id": 6, "name": "Frank", "balance": 650} | postgres   | 2026-11-10 12:39:42.542274+03
        3 | trigger_lab | DELETE    |      6 | {"id": 6, "name": "Frank", "balance": 650} |                                            | postgres   | 2026-11-10 12:39:42.549094+03
        4 | trigger_lab | UPDATE    |      2 | {"id": 2, "name": "Bob", "balance": 200}   | {"id": 2, "name": "Bob", "balance": 210}   | postgres   | 2026-11-10 12:49:37.180587+03
        5 | trigger_lab | UPDATE    |      3 | {"id": 3, "name": "Carol", "balance": 300} | {"id": 3, "name": "Carol", "balance": 310} | postgres   | 2026-11-10 12:49:37.180587+03
        6 | trigger_lab | UPDATE    |      4 | {"id": 4, "name": "Dave", "balance": 400}  | {"id": 4, "name": "Dave", "balance": 410}  | postgres   | 2026-11-10 12:49:37.180587+03
        7 | trigger_lab | UPDATE    |      1 | {"id": 1, "name": "Ali", "balance": 150}   | {"id": 1, "name": "Ali", "balance": 160}   | postgres   | 2026-11-10 12:49:37.180587+03
(7 rows)


Computer_Courses=#
Computer_Courses=#
Computer_Courses=# --======== Additional Test: массовое обновление с аудитом

Computer_Courses=#
Computer_Courses=# UPDATE trigger_lab SET balance = balance + 5;
NOTICE:  Statement-level trigger: UPDATE on trigger_lab, by postgres
UPDATE 4
Computer_Courses=#
Computer_Courses=# SELECT operation, count(*) FROM trigger_audit GROUP BY operation;
 operation | count
-----------+-------
 INSERT    |     1
 DELETE    |     1
 UPDATE    |     9
(3 rows)


Computer_Courses=# --============================= Событийный триггер для контроля DDL ================================

Computer_Courses=#
Computer_Courses=# CREATE OR REPLACE FUNCTION trg_ddl_log()
Computer_Courses-# RETURNS event_trigger
Computer_Courses-# LANGUAGE plpgsql
Computer_Courses-# AS $$
Computer_Courses$# BEGIN
Computer_Courses$#     RAISE NOTICE 'DDL command detected: %', tg_tag;
Computer_Courses$# END;
Computer_Courses$# $$;
CREATE FUNCTION
Computer_Courses=#
Computer_Courses=# CREATE EVENT TRIGGER trg_ddl
Computer_Courses-# ON ddl_command_start
Computer_Courses-# EXECUTE FUNCTION trg_ddl_log();
CREATE EVENT TRIGGER
Computer_Courses=#
Computer_Courses=#
Computer_Courses=# --============================= Testing ================================
Computer_Courses=#
Computer_Courses=#
Computer_Courses=# CREATE TABLE test_ddl (id int);
NOTICE:  DDL command detected: CREATE TABLE
CREATE TABLE
Computer_Courses=#
Computer_Courses=#
Computer_Courses=# DROP TABLE test_ddl;
NOTICE:  DDL command detected: DROP TABLE
DROP TABLE
Computer_Courses=#
Computer_Courses=#