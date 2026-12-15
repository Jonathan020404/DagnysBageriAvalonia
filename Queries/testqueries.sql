-- Active: 1795596970944@@127.0.0.1@5432@bakerydb

INSERT INTO cities (cityname)
VALUES
    ('Göteborg'),
    ('Mölndal');

INSERT INTO postalcodes (postalcode, city_id)
VALUES
    ('42215', 1),
    ('43130', 2);

INSERT INTO addresses (addressline, postalcode_id)
VALUES
    ('Mjölvägen 1', 1),
    ('Sockervägen 2', 2);

INSERT INTO suppliers (
    suppliername,
    contactperson,
    phone,
    email,
    address_id
)
VALUES
    ('Mjölbolaget', 'Anna Andersson', '0701111111', 'anna@mail.se', 1),
    ('Sockerbolaget', 'Erik Eriksson', '0702222222', 'erik@mail.se', 2);

INSERT INTO ingredients (
    itemnumber,
    ingredientname,
    minstock
)
VALUES
    ('i001', 'Mjöl', 10),
    ('i002', 'Socker', 5);

INSERT INTO supplieringredients (
    supplier_id,
    ingredient_id,
    price
)
VALUES
    (1, 1, 12),
    (2, 2, 15);

INSERT INTO products (productname)
VALUES
    ('Bröd'),
    ('Kakor');

INSERT INTO recipes (product_id, quantity)
VALUES
    (1, 10),
    (2, 20);

INSERT INTO recipeingredients (
    recipe_id,
    ingredient_id,
    quantity
)
VALUES
    (1, 1, 2),
    (2, 2, 1);

INSERT INTO purchases (
    supplieringredient_id,
    quantity,
    price
)
VALUES
    (1, 50, 12),
    (2, 20, 15);

INSERT INTO stockwithdrawals (
    ingredient_id,
    quantity
)
VALUES
    (1, 15),
    (2, 16);
