----In session 1
BEGIN;
UPDATE lock_lab SET balance = 150 WHERE id = 1;

-- IN session 3 for checking the status
SELECT pid, state, wait_event_type, wait_event, query
FROM pg_stat_activity
WHERE state <> 'idle' AND pid <> pg_backend_pid();

-- In session 2
-- we are going to change the row that we have locked already. 
BEGIN;
UPDATE lock_lab SET balance = 999 WHERE id = 1;

-- In session 3 for checking the status.
 
SELECT pid, state, wait_event_type, wait_event, query
FROM pg_stat_activity
WHERE state <> 'idle' AND pid <> pg_backend_pid();

--For the solution.
we are going to do the Commit in first session.

Commit;

===========================
deadlock

Session 1
UPDATE lock_lab SET balance = 100 WHERE id = 1;
UPDATE lock_lab SET balance = 200 WHERE id = 2;

--We are blocking the row In session 1

BEGIN;
UPDATE lock_lab SET balance = 111 WHERE id = 1;

--We are blocking the row In session 2

BEGIN;
UPDATE lock_lab SET balance = 222 WHERE id = 2;

--session 1 wants to get the second row. 
--in session 1: 
UPDATE lock_lab SET balance = 333 WHERE id = 2;

--session 2 wants to get the first row. 
-- in session 2
UPDATE lock_lab SET balance = 444 WHERE id = 1;




--Session 1 we are doing the COMMIT;
COMMIT;


--For checking the deadlock counter.

SELECT datname, deadlocks, xact_rollback, conflicts
FROM pg_stat_database
WHERE datname = 'Computer_Courses';
