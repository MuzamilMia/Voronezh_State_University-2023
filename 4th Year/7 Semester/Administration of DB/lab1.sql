--=============================== 1.group roles 
CREATE ROLE db_admin NOLOGIN;
CREATE ROLE academic_manager NOLOGIN;
CREATE ROLE infrastructure_manager NOLOGIN;

CREATE ROLE teacher_role NOLOGIN;
CREATE ROLE student_role NOLOGIN;
CREATE ROLE course_role NOLOGIN;

CREATE ROLE equipment_role NOLOGIN;
CREATE ROLE classroom_role NOLOGIN;

--===== NOLOGIN=These roles are permission containers, not user accounts.
--=============================== 2.Implement nested roles
-- Academic hierarchy
GRANT teacher_role TO academic_manager;
GRANT student_role TO academic_manager;
GRANT course_role TO academic_manager;

-- Infrastructure hierarchy
GRANT equipment_role TO infrastructure_manager;
GRANT classroom_role TO infrastructure_manager;

-- Administrator inherits both manager roles
GRANT academic_manager TO db_admin;
GRANT infrastructure_manager TO db_admin;

--Cheacking the hierarchy
SELECT
    parent.rolname AS granted_to,
    child.rolname AS role_inherited
FROM pg_auth_members AS m
JOIN pg_roles AS parent
    ON parent.oid = m.member
JOIN pg_roles AS child
    ON child.oid = m.roleid
ORDER BY parent.rolname, child.rolname;

--=============================== 3.Assign privileges
---3.1 Give roles access to the existing schema
-- Allow users to resolve object names in the schema
GRANT USAGE ON SCHEMA public TO academic_manager;
GRANT USAGE ON SCHEMA public TO infrastructure_manager;
GRANT USAGE ON SCHEMA public TO teacher_role;
GRANT USAGE ON SCHEMA public TO student_role;
GRANT USAGE ON SCHEMA public TO course_role;
GRANT USAGE ON SCHEMA public TO equipment_role;
GRANT USAGE ON SCHEMA public TO classroom_role;

-- Administrative role
GRANT USAGE, CREATE ON SCHEMA public TO db_admin;

-- 3.2 Grant access to academic tables
GRANT SELECT ON
    public.Teacher,
    public.Direction,
    public.Teacher_Direction,
    public.Course,
    public.CourseTheme,
    public.Category,
    public.Lesson
TO teacher_role;

-- Students: read course and lesson information
GRANT SELECT ON
    public.Course,
    public.CourseTheme,
    public.Category,
    public.Lesson
TO student_role;

-- Course managers: manage course-related data
GRANT SELECT, INSERT, UPDATE, DELETE ON
    public.Course,
    public.CourseTheme,
    public.Category,
    public.Course_Dependenc
TO course_role;

-- Equipment managers
GRANT SELECT, INSERT, UPDATE ON
    public.Equipment,
    public.Type_equipment,
    public.Status
TO equipment_role;

-- Classroom managers
GRANT SELECT, INSERT, UPDATE ON
    public.Building,
    public.Classroom
TO classroom_role;

-- 3.3. Give the database administrator broad object privileges
GRANT ALL PRIVILEGES ON ALL TABLES IN SCHEMA public
TO db_admin;

GRANT ALL PRIVILEGES ON ALL SEQUENCES IN SCHEMA public
TO db_admin;

GRANT EXECUTE ON ALL FUNCTIONS IN SCHEMA public
TO db_admin;

--=============================== 4. Create login users and assign roles
CREATE ROLE admin_user WITH LOGIN PASSWORD '123';
CREATE ROLE teacher_user WITH LOGIN PASSWORD '123';
CREATE ROLE student_user WITH LOGIN PASSWORD '123';
CREATE ROLE infrastructure_user WITH LOGIN PASSWORD '123';

-- ASSIGN THE ROLES
GRANT db_admin TO admin_user;
GRANT teacher_role TO teacher_user;
GRANT student_role TO student_user;
GRANT infrastructure_manager TO infrastructure_user;

--=============================== 5. GRANT, WITH GRANT OPTION, REVOKE, and CASCADE
-- 5.1 Grant permission to read a table
GRANT SELECT ON public.Course TO teacher_role;
-- 5.2 Grant permission with delegation
GRANT SELECT ON public.Course
TO course_role
WITH GRANT OPTION;

-- 5.3 REVOKE+CASCADE
CREATE ROLE grant_demo_owner NOLOGIN;
CREATE ROLE grant_demo_a NOLOGIN;
CREATE ROLE grant_demo_b NOLOGIN;

CREATE TABLE public.grant_demo (
    id integer PRIMARY KEY,
    description text
);

GRANT SELECT ON public.grant_demo
TO grant_demo_owner WITH GRANT OPTION;

GRANT SELECT ON public.grant_demo
TO grant_demo_a
WITH GRANT OPTION;

-- Execute this next grant as grant_demo_a, or through an
-- authorized session using SET ROLE when properly configured:
GRANT SELECT ON public.grant_demo TO grant_demo_b;

--To revoke the original grant and cascade to dependent grants:
REVOKE SELECT ON public.grant_demo
FROM grant_demo_a CASCADE;

DROP TABLE public.grant_demo;
DROP ROLE grant_demo_b;
DROP ROLE grant_demo_a;
DROP ROLE grant_demo_owner;

--=============================== 6. Metadata
--6.1 List roles and their attributes
SELECT
    rolname,
    rolsuper,
    rolinherit,
    rolcreaterole,
    rolcreatedb,
    rolcanlogin,
    rolvaliduntil
FROM pg_roles where rolname like '%role%' or rolname like '%user%'
ORDER BY rolname;

--6.2 Inspect nested role (hairarechy) memberships

SELECT
    granted_role.rolname AS granted_role,
    member_role.rolname AS member,
    m.admin_option
FROM pg_auth_members AS m
JOIN pg_roles AS granted_role
    ON granted_role.oid = m.roleid
JOIN pg_roles AS member_role
    ON member_role.oid = m.member
ORDER BY granted_role.rolname, member_role.rolname;

-- 6.3 table privileges
SELECT
    grantee,
    table_schema,
    table_name,
    privilege_type,
    is_grantable
FROM information_schema.role_table_grants
WHERE table_schema = 'public' and (grantee like '%role%' or grantee like '%user%')
ORDER BY grantee, table_name, privilege_type;

--6.4 Check effective privileges on important tables
SELECT
    r.rolname AS role_name,
    has_table_privilege(r.oid, 'public.Course', 'SELECT')
        AS can_read_courses,
    has_table_privilege(r.oid, 'public.Course', 'INSERT')
        AS can_insert_courses,
    has_table_privilege(r.oid, 'public.StudentPerformance', 'SELECT')
        AS can_read_performance,
    has_table_privilege(r.oid, 'public.Equipment', 'UPDATE')
        AS can_update_equipment
FROM pg_roles AS r
WHERE r.rolname IN (
    'teacher_user',
    'student_user',
    'infrastructure_user',
    'admin_user'
)
ORDER BY r.rolname;

--=============================== 7. Test access under different users 
set role teacher_user;
SELECT * FROM public.Course LIMIT 5; --succeed
SELECT * FROM public.Equipment LIMIT 5; --fail

set role student_user;
SELECT * FROM public.Course LIMIT 5;  --succeed
SELECT * FROM public.StudentPerformance LIMIT 5; --fail

set role infrastructure_user;
SELECT * FROM public.Equipment LIMIT 5; --succeed
SELECT * FROM public.Classroom LIMIT 5; --succeed

set role admin_user;
SELECT * FROM public.StudentPerformance LIMIT 5;
SELECT * FROM public.Equipment LIMIT 5;

--================================ Test REVOKE
-- now he can read
SELECT has_table_privilege(
    'teacher_user',
    'public.Course',
    'SELECT'
) AS can_read_courses;
-- but now he can not
REVOKE SELECT ON public.Course FROM teacher_role;

SELECT has_table_privilege(
    'teacher_user',
    'public.Course',
    'SELECT'
) AS can_read_courses;

--================= DROP ROLE
CREATE ROLE temporary_test_role NOLOGIN;
ALTER ROLE temporary_test_role NOLOGIN;
DROP ROLE temporary_test_role;

select current_user;
set role student_user;