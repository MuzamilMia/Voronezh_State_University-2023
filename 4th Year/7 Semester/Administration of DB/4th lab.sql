--=================== we are making the table for the lab==============
DROP TABLE IF EXISTS func_lab;
CREATE TABLE func_lab (
    id      integer PRIMARY KEY,
    name    text,
    balance integer
);

INSERT INTO func_lab VALUES
    (1, 'Ali',   100),
    (2, 'Bob',   200),
    (3, 'Carol', 300);

SELECT * FROM func_lab;

--====================== Создание функций / and calling to it ===================
CREATE OR REPLACE FUNCTION get_balance(p_name text)
RETURNS integer
LANGUAGE plpgsql
AS $$
DECLARE
    v_balance integer;
BEGIN
    SELECT balance INTO v_balance
    FROM func_lab
    WHERE name = p_name;
    RETURN v_balance;
END;
$$;

-- calling to it
SELECT get_balance('Ali');


--================= Функция, возвращающая таблицу ====================
CREATE OR REPLACE FUNCTION get_students_above(p_min integer)
RETURNS TABLE(id integer, name text, balance integer)
LANGUAGE plpgsql
AS $$
BEGIN
    RETURN QUERY
    SELECT f.id, f.name, f.balance
    FROM func_lab f
    WHERE f.balance >= p_min;
END;
$$;

-- calling to it
SELECT * FROM get_students_above(150);

--============================ SECURITY INVOKER and SECURITY DEFINER ================
DROP ROLE IF EXISTS limited_user;
CREATE ROLE limited_user LOGIN PASSWORD 'user_pass';

GRANT CONNECT ON DATABASE "Computer_Courses" TO limited_user;
GRANT USAGE ON SCHEMA public TO limited_user;

-- Function SECURITY INVOKER

CREATE OR REPLACE FUNCTION get_balance_invoker(p_name text)
RETURNS integer
LANGUAGE plpgsql
SECURITY INVOKER
AS $$
DECLARE
    v_balance integer;
BEGIN
    SELECT balance INTO v_balance
    FROM func_lab
    WHERE name = p_name;
    RETURN v_balance;
END;
$$;

GRANT EXECUTE ON FUNCTION get_balance_invoker(text) TO limited_user;


--====== function SECURITY DEFINER =========

CREATE OR REPLACE FUNCTION get_balance_definer(p_name text)
RETURNS integer
LANGUAGE plpgsql
SECURITY DEFINER
AS $$
DECLARE
    v_balance integer;
BEGIN
    SELECT balance INTO v_balance
    FROM func_lab
    WHERE name = p_name;
    RETURN v_balance;
END;
$$;

ALTER FUNCTION get_balance_definer(text) SET search_path = public, pg_temp;

GRANT EXECUTE ON FUNCTION get_balance_definer(text) TO limited_user;



--========Cheaking ======
\c Computer_Courses limited_user 
--user_pass    This is the password. 

psql -U limited_user -d Computer_Courses
SELECT * FROM func_lab;
-- no permission will be there

SELECT get_balance_invoker('Ali');
-- also will be no permission there

SELECT get_balance_definer('Ali');
-- here will be the permission


--================================ Optimization for these functions ===========
EXPLAIN (ANALYZE, COSTS)
SELECT * FROM func_lab WHERE balance > 150;

EXPLAIN (ANALYZE, COSTS)
SELECT * FROM get_students_above(150);


--============================================== Процедура и отличие от функции =============================
-- We are making the procedure
CREATE OR REPLACE PROCEDURE transfer_balance(
    p_from_id integer,
    p_to_id   integer,
    p_amount  integer
)
LANGUAGE plpgsql
AS $$
DECLARE
    v_from_balance integer;
BEGIN
    SELECT balance INTO v_from_balance
    FROM func_lab WHERE id = p_from_id;

    IF v_from_balance < p_amount THEN
        RAISE EXCEPTION 'Not enough money';
    END IF;

    UPDATE func_lab SET balance = balance - p_amount WHERE id = p_from_id;
    UPDATE func_lab SET balance = balance + p_amount WHERE id = p_to_id;

    RAISE NOTICE 'Transfer % done: % -> %', p_amount, p_from_id, p_to_id;
END;
$$;


--======== calling to the Procedure 
CALL transfer_balance(1, 2, 50);
SELECT * FROM func_lab;


--===================================== Function with the COMMIT Error =================
CREATE OR REPLACE FUNCTION demo_func_commit()
RETURNS void LANGUAGE plpgsql
AS $$
BEGIN
    COMMIT;
END;
$$;

---==================================== Procedure without the COMMIT Error ============
CREATE OR REPLACE PROCEDURE demo_proc_commit()
LANGUAGE plpgsql
AS $$
BEGIN
    INSERT INTO func_lab VALUES (99, 'Temp', 0);
    COMMIT;
END;
$$;

CALL demo_proc_commit();
SELECT * FROM func_lab WHERE id = 99;


--== Cheacking it
BEGIN;
CALL demo_proc_commit();
COMMIT;







DROP FUNCTION IF EXISTS get_balance(text);
DROP FUNCTION IF EXISTS get_students_above(integer);
DROP FUNCTION IF EXISTS get_balance_invoker(text);
DROP FUNCTION IF EXISTS get_balance_definer(text);
DROP PROCEDURE IF EXISTS transfer_balance(integer, integer, integer);
DROP PROCEDURE IF EXISTS demo_proc_commit();
DROP TABLE IF EXISTS func_lab;
DROP ROLE IF EXISTS limited_user;