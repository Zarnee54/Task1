create database Task1
use Task1 

create table course(
c_id int identity(1,1) primary key,
c_name nvarchar(50),
c_code nvarchar(20),
Thours int,
 constraint c_credithours
        check (Thours BETWEEN 1 AND 6)

)

create table student(
s_id int identity(1,1) primary key,
fname nvarchar(50),
lname nvarchar(50),
phone_number nvarchar(100),
email nvarchar(150)
)

create table teacher(
t_id int identity(1,1) primary key,
fname nvarchar(50),
lname nvarchar(50),
email nvarchar(150),
phone_number nvarchar(100)

)

CREATE TABLE StudentCourses
(
    StudentId INT NOT NULL,

    CourseId INT NOT NULL
)
