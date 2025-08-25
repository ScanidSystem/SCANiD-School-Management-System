
insert into freshiptypes (freeshiptype, isactive)
select distinct rulename, 1  from FreeshipRules