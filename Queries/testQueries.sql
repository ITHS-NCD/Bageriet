INSERT INTO cities(
    city
)VALUES(
    'Göteborg'
),(
    'Stockholm'
),(
    'Malmö'
);

DELETE FROM cities;

INSERT INTO "postalCodes"(
    code, 
    "cityId"
)VALUES(
    '411 01',
    1
),(
    '412 50',
    1
),(
    '413 01',
    1
),(
    '111 20',
    2
),(
    '114 55',
    2
),(
    '118 20',
    2
),(
    '211 20',
    3
),(
    '214 32',
    3
),(
    '217 45',
    3
);

DELETE FROM "postalCodes";

INSERT INTO addresses("addressLine","postalCodeId")
VALUES(
    'Avenyn 10',
    1
),(
    'Kungsportsplatsen 2',
    1
),(
    'Vasagatan 15',
    2
),(
    'Drottninggatan 25',
    2
),(
    'Sveavägen 45',
    4
),(
    'Götgatan 30',
    5
),(
    'Södra Förstadsgatan 10',
    7
),(
    'Lilla Torg 5',
    8
),(
    'Ribersborgsvägen 20',
    9
);

DELETE FROM addresses;

INSERT INTO "contactPersons"(
    "firstName",
    "lastName",
    email,
    phone
)
VALUES(
    'Johan',
    'Andersson',
    'andsersson@mail.com',
    '0701234567'
),(
    'Emma',
    'Karlsson',
    'karlsson@mail.com',
    '0702345678'
),(
    'Erik',
    'Johansson',
    'johansson@mail.com',
    '0703456789'
),(
    'Sara',
    'Nilsson',
    'nilsson@mail.com',
    '0704567890'
),(
    'Marcus',
    'Larsson',
    'larsson@mail.com',
    '0705678901'
),(
    'Anna',
    'Eriksson',
    'eriksson@mail.com',
    '0706789012'
),(
    'Oscar',
    'Persson',
    'persson@mail.com',
    '0707890123'
),(
    'Maja',
    'Svensson',
    'svensson@mail.com',
    '0708901234'
),(
    'Daniel',
    'Gustavsson',
    'gustavsson@mail.com',
    '0709012345'
);

INSERT INTO suppliers(
    "supplierName",
    "contactPersonId",
    "addressId"
)VALUES(
    'Martin & Servera',
    1,
    1
),(
    'Kobia AB',
    2,
    2
),(
    'KåKå AB',
    3,
    3
),(
    'Nord Mills',
    4,
    4
),(
    'Arla Foods',
    5,
    5
);

