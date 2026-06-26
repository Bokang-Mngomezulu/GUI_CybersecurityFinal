-- creating a database named prog_task --
create database whitney_task;



-- use the prog_task database --
use whitney_task;
GO

-- creating a table [ entity ] --
-- columns are task_id, task_name, task_description,task_dueDate, task_status --
-- List of the columns
-- task_id datatype int, and auto-increment
-- task_name datatype varchar(put the number of characters)
-- Task_description datatype varchar(put the number of letters)
-- task_dueDate datatype varchar(put the number of letters)
-- task_status datatype varchar(put the number of letters)

-- creating the table as tasks when doing the POE
create table tasks_manager(
task_id int primary key identity(1,1),
task_name varchar(100),
task_description varchar(100),
task_dueDate varchar(100),
task_status varchar(20)
);

-- select all from the table task_manager
select * from tasks_manager;