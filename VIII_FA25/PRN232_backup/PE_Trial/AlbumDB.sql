create database PRN231_SP24_AlbumDB
use PRN231_SP24_AlbumDB

create table UserRole
(
Id int identity primary key,
Username nvarchar(250) unique,
Passphrase varchar(250),
UserRole int 
)
GO

insert into UserRole values ('admin','admin@123', 1)
insert into UserRole values ('staff','staff@123', 2)
insert into UserRole values ('member','member@123', 3)
GO

-- Tạo bảng Album
CREATE TABLE Album (
    AlbumID INT IDENTITY PRIMARY KEY ,  -- Khóa chính tự động tăng cho mỗi album mới
    Title VARCHAR(255) NOT NULL,             -- Tên của album
    Artist VARCHAR(255) NOT NULL,            -- Tên nghệ sĩ hoặc ban nhạc
    ReleaseDate DATE                         -- Ngày phát hành album
);

-- Thêm album vào bảng Album
INSERT INTO Album (Title, Artist, ReleaseDate)
VALUES 
    ('Abbey Road', 'The Beatles', '1969-09-26'),
    ('Thriller', 'Michael Jackson', '1982-11-30'),
    ('The Dark Side of the Moon', 'Pink Floyd', '1973-03-01');


-- Tạo bảng Song
CREATE TABLE Song (
    SongID INT Identity PRIMARY KEY ,   -- Khóa chính tự động tăng cho mỗi bài hát mới
    Title VARCHAR(255) NOT NULL,             -- Tên bài hát
    Duration INT,                            -- Thời lượng bài hát tính bằng giây
    AlbumID INT,                             -- Khóa ngoại liên kết với bảng Album
    FOREIGN KEY (AlbumID) REFERENCES Album(AlbumID)
        ON DELETE CASCADE                    -- Nếu album bị xoá, các bài hát liên quan cũng sẽ bị xoá
);

-- Thêm bài hát vào bảng Song
INSERT INTO Song (Title, Duration, AlbumID)
VALUES 
    ('Come Together', 259, 1),
    ('Something', 183, 1),
    ('Maxwell Silver Hammer', 207, 1),
    ('Oh! Darling', 193, 1),
    ('Octopus Garden', 170, 1),
    ('Beat It', 258, 2),
    ('Billie Jean', 294, 2),
    ('Human Nature', 242, 2),
    ('P.Y.T. (Pretty Young Thing)', 238, 2),
    ('Wanna Be Starting Something', 362, 2);

