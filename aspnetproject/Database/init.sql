IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='GalleryImages' AND xtype='U')
BEGIN
    CREATE TABLE GalleryImages (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        Name NVARCHAR(MAX) NOT NULL,
        Description NVARCHAR(MAX) NOT NULL,
        Category NVARCHAR(MAX) NOT NULL,
        Url NVARCHAR(MAX) NOT NULL
    );
END

IF NOT EXISTS (SELECT * FROM GalleryImages)
BEGIN
    INSERT INTO GalleryImages (Name, Description, Category, Url) VALUES
    ('Fluffy', 'A beautiful white cat', 'White Cats', 'https://hips.hearstapps.com/hmg-prod/images/white-cat-breeds-kitten-in-grass-67bf648a54a3b.jpg?crop=1.00xw:0.752xh;0,0.147xh&resize=1800:*'),
    ('Shadow', 'Small tiger cat with striking stripes', 'Tiger Cats', 'https://www.purina.co.uk/sites/default/files/styles/ttt_image_original/public/2020-11/Top-5-Cats-That-Look-Like-Tigers-Leopards-and-OtherHERO.webp?itok=R9FTW07N'),
    ('Lora', 'Adorable bread.', 'Orange Cats', 'https://images.unsplash.com/photo-1519052537078-e6302a4968d4?w=400&h=300&fit=crop'),
    ('Luna', 'Sleepy white cat on the floor', 'White Cats', 'https://images.pexels.com/photos/10891007/pexels-photo-10891007.jpeg'),
    ('The Killer', 'Cat meowing for food with knife', 'Colorful Cats', 'https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcSf8RTqAtrCA62JwdXfVg4JwSuGrNJ9IzTPug&s');
END