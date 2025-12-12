create database ado

use ado

create table books(id int primary key identity(1,1),
title varchar(50),author varchar(50),price money)

select * from books