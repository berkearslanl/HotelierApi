--işlemi statik yapma
Update Abouts set RoomCount=(select count(*) from Rooms),
StaffCount=(select count(*)from Staffs),
CustomerCount=(select count(*) from Gusest)
select * from Abouts

--trigger oluşturma

--room için
Create trigger RoomIncrease
on Rooms
After Insert
as
Update Abouts set RoomCount=RoomCount+1

Create trigger RoomDecrease
on Rooms
After delete
as
Update Abouts set RoomCount=RoomCount-1

--staff için
Create trigger StaffIncrease
on Staffs
After Insert
as
Update Abouts set StaffCount=StaffCount+1

Create trigger StaffDecrease
on Staffs
After delete
as
Update Abouts set StaffCount=StaffCount-1

--guest için
Create trigger GuestIncrease
on Gusest
After Insert
as
Update Abouts set CustomerCount=CustomerCount+1

Create trigger GuestDecrease
on Gusest
After delete
as
Update Abouts set CustomerCount=CustomerCount-1