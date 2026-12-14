INSERT INTO cities(
    city
)VALUES(
    "Göteborg"
),(
    "Stockholm"
),(
    "Malmö"
);

DELETE FROM cities;

INSERT INTO "postalCodes"(code, "cityId")
VALUES(12345, 1),(23456, 2);

INSERT INTO addresses("addressLine","postalCodeId")
VALUES(
    "Avenyn 10",
    1
);,(
    "addressLine": "Kungsportsplatsen 2",
    "postalCodeId": 1
),(
    "addressLine": "Vasagatan 15",
    "postalCodeId": 2
),(
    "addressLine": "Drottninggatan 25",
    "postalCodeId": 4
),(
    "addressLine": "Sveavägen 45",
    "postalCodeId": 5
),(
    "addressLine": "Götgatan 30",
    "postalCodeId": 6
),(
    "addressLine": "Södra Förstadsgatan 10",
    "postalCodeId": 7
),(
    "addressLine": "Lilla Torg 5",
    "postalCodeId": 8
),(
    "addressLine": "Ribersborgsvägen 20",
    "postalCodeId": 9
);

INSERT INTO "contactPersons"()
VALUES(
    "firstName": "Johan",
    "lastName": "Andersson",
    "email": "johan.andersson@mail.com",
    "phone": "0701234567",
    "addressId": 1
)

