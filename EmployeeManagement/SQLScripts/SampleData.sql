USE [EmployeeDB] 
GO

-- Insert sample statuses
IF NOT EXISTS (SELECT 1 FROM status WHERE id = 1)
BEGIN
    INSERT INTO status (id, name) VALUES 
    (1, 'Active'),
    (2, 'Inactive'),
    (3, 'Terminated'),
    (4, 'On Leave');
END
GO

-- Insert sample departments
IF NOT EXISTS (SELECT 1 FROM deps WHERE id = 1)
BEGIN
    INSERT INTO deps (id, name) VALUES 
    (1, 'Human Resources'),
    (2, 'Information Technology'),
    (3, 'Finance'),
    (4, 'Marketing'),
    (5, 'Operations'),
    (6, 'Sales');
END
GO

-- Insert sample posts (positions)
IF NOT EXISTS (SELECT 1 FROM posts WHERE id = 1)
BEGIN
    INSERT INTO posts (id, name) VALUES 
    (1, 'Manager'),
    (2, 'Developer'),
    (3, 'Analyst'),
    (4, 'Specialist'),
    (5, 'Coordinator'),
    (6, 'Director'),
    (7, 'Assistant'),
    (8, 'Consultant');
END
GO

-- Insert sample employees
IF NOT EXISTS (SELECT 1 FROM persons WHERE id = 1)
BEGIN
    INSERT INTO persons (id, last_name, first_name, second_name, status, id_dep, id_post, date_employ, date_uneploy) VALUES 
    (1, 'Smith', 'John', 'Michael', 1, 2, 2, '2020-01-15', NULL),
    (2, 'Johnson', 'Sarah', 'Elizabeth', 1, 1, 1, '2019-03-20', NULL),
    (3, 'Williams', 'Robert', 'James', 3, 2, 1, '2018-06-10', '2023-12-01'),
    (4, 'Brown', 'Emily', 'Grace', 1, 3, 3, '2021-09-05', NULL),
    (5, 'Davis', 'Michael', 'David', 2, 4, 4, '2022-02-14', NULL),
    (6, 'Miller', 'Jessica', 'Ann', 1, 2, 2, '2020-11-30', NULL),
    (7, 'Wilson', 'Christopher', 'Lee', 3, 5, 5, '2017-08-22', '2023-08-15'),
    (8, 'Moore', 'Ashley', 'Marie', 1, 6, 6, '2019-12-03', NULL),
    (9, 'Taylor', 'Daniel', 'Scott', 1, 3, 3, '2021-04-18', NULL),
    (10, 'Anderson', 'Lisa', 'Jane', 4, 1, 7, '2022-07-12', NULL),
    (11, 'Thomas', 'Matthew', 'Paul', 1, 2, 8, '2020-05-25', NULL),
    (12, 'Jackson', 'Amanda', 'Rose', 3, 4, 4, '2018-10-08', '2023-06-30'),
    (13, 'White', 'David', 'Andrew', 1, 5, 5, '2021-01-20', NULL),
    (14, 'Harris', 'Jennifer', 'Nicole', 1, 6, 6, '2019-07-15', NULL),
    (15, 'Martin', 'James', 'Robert', 2, 3, 3, '2022-03-10', NULL);
END
GO

PRINT 'Sample data inserted successfully!'
