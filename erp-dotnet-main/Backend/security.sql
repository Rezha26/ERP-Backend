CREATE TABLE ms_role (
    id SERIAL PRIMARY KEY,
    role VARCHAR(200)NULL UNIQUE
);

CREATE TABLE dashboard_attribute (
    id SERIAL PRIMARY KEY,
    nama VARCHAR(200) NOT NULL,
    "order" INT NOT NULL
);


CREATE TABLE dashboard_akses (
    id SERIAL PRIMARY KEY,
    dashboard_attribute_id INT NOT NULL,
    role INT NOT NULL,
    akses BOOLEAN,
);




CREATE TABLE main_menu (
    id SERIAL PRIMARY KEY,
    url VARCHAR(255) ,
    nama VARCHAR(100) NOT NULL,
    "order" INT,
    icon VARCHAR(100)
);
CREATE TABLE main_akses_role (
    id SERIAL PRIMARY KEY,
    id_menu INT NOT NULL,
    role INT NOT NULL,
    akses BOOLEAN NOT NULL DEFAULT FALSE
);

-- Tabel submenu
CREATE TABLE submenu (
    id SERIAL PRIMARY KEY,
    nama VARCHAR(200) NOT NULL,
    url VARCHAR(200),
    id_menu INT NOT NULL ,
    "order" INT NOT NULL,
    icon VARCHAR(200)
);
-- Tabel submenu_role
CREATE TABLE submenu_role (
    id SERIAL PRIMARY KEY,
    id_submenu INT NOT NULL,
    role INT ,
    akses INT
);



-- Tabel submenu_attribute
CREATE TABLE submenu_attribute (
    id SERIAL PRIMARY KEY,
    id_submenu INT NOT NULL,
    nama VARCHAR(200) NOT NULL,
    "order" INT NOT NULL
);


