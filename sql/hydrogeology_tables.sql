-- =============================================================================
-- climsoft_hydrogeology : corrected script
-- =============================================================================
CREATE DATABASE IF NOT EXISTS climsoft_hydrogeology;
USE climsoft_hydrogeology;

SET FOREIGN_KEY_CHECKS = 0;
DROP TABLE IF EXISTS id_element, mesurements_details, laboratory_details, pumping_test, 
                     water_point, sous_colline, colline, commune, province, pays;
SET FOREIGN_KEY_CHECKS = 1;

-- -----------------------------------------------------------------------------
-- Administrative hierarchy
-- -----------------------------------------------------------------------------
CREATE TABLE pays(
   id_pays INT,
   BurundiShape INT,
   nom_pays VARCHAR(50),
   PRIMARY KEY(id_pays)
);

CREATE TABLE province(
   id_province INT,
   id_pays INT,
   Burundi_Admin_1_Provinces INT,
   nom_province VARCHAR(50),
   id_pays_1 INT NOT NULL,
   PRIMARY KEY(id_province),
   FOREIGN KEY(id_pays_1) REFERENCES pays(id_pays)
);

CREATE TABLE commune(
   id_commune INT,
   id_province INT,
   Burundi_Admin_2_Communes INT,
   nom_commune VARCHAR(50),
   id_province_1 INT NOT NULL,
   PRIMARY KEY(id_commune),
   FOREIGN KEY(id_province_1) REFERENCES province(id_province)
);

CREATE TABLE colline(
   id_colline INT,
   id_commune INT,
   Burundi_Admin_3_Collines INT,
   nom_colline VARCHAR(50),
   id_commune_1 INT NOT NULL,
   PRIMARY KEY(id_colline),
   FOREIGN KEY(id_commune_1) REFERENCES commune(id_commune)
);

CREATE TABLE sous_colline(
   id_sous_colline INT,
   Burundi_Admin_4_Sous_Collines INT,
   nom_sous_colline VARCHAR(50),
   id_colline INT NOT NULL,
   PRIMARY KEY(id_sous_colline),
   FOREIGN KEY(id_colline) REFERENCES colline(id_colline)
);

CREATE TABLE water_point(
   id_wp INT,
   id_colline INT,
   id_sous_colline INT,
   type_point VARCHAR(50),
   name_wp VARCHAR(50),
   latitude DECIMAL(15,2),
   longitude DECIMAL(15,2),
   altitude DECIMAL(15,2),
   lat_long_method VARCHAR(50),
   contractor_company VARCHAR(50),
   execution_method VARCHAR(50),
   document VARCHAR(50),
   owner VARCHAR(50),
   `usage` VARCHAR(50), -- Correction : usage est un mot réservé
   description TEXT,
   created_dated VARCHAR(50),
   updated_date DATE,
   created_by VARCHAR(50) NOT NULL,
   id_sous_colline_1 INT NOT NULL,
   PRIMARY KEY(id_wp, id_colline),
   FOREIGN KEY(id_sous_colline_1) REFERENCES sous_colline(id_sous_colline)
);

CREATE TABLE pumping_test(
   id_point VARCHAR(50),
   Date_pumping DATE,
   Type_pumping VARCHAR(50),
   start_time_ TIME,
   Duration INT NOT NULL,
   used_method VARCHAR(50) NOT NULL,
   number_of_steps_ INT NOT NULL,
   static_level_initial DECIMAL(15,2) NOT NULL,
   max_water_level_drop_ DECIMAL(15,2) NOT NULL,
   water_level_stabilize DECIMAL(15,2),
   total_drawdown DECIMAL(15,2),
   discharge_max VARCHAR(50) NOT NULL,
   critical_discharge VARCHAR(50),
   constant_discharge_maintained DECIMAL(15,2),
   recommended_descharge VARCHAR(50),
   coefficient_B DECIMAL(15,2),
   coefficient_C DECIMAL(15,2),
   Borehole_efficiency_ DECIMAL(15,2),
   transmissivite DECIMAL(15,2),
   storage_coefficient VARCHAR(50),
   recovery_time VARCHAR(50),
   created_by VARCHAR(50) NOT NULL,
   date_creation_ DATETIME,
   id_wp INT NOT NULL,
   id_colline INT NOT NULL,
   PRIMARY KEY(id_point, Date_pumping, Type_pumping, start_time_),
   FOREIGN KEY(id_wp, id_colline) REFERENCES water_point(id_wp, id_colline)
);

CREATE TABLE laboratory_details(
   id_labo VARCHAR(50),
   name_labo VARCHAR(50),
   countrry VARCHAR(50),
   certification BOOLEAN, -- Correction : LOGICAL remplacé par BOOLEAN
   certification_name VARCHAR(50),
   certification_date DATE,
   start_date_labo DATE,
   PRIMARY KEY(id_labo)
);

CREATE TABLE mesurements_details(
   Datetime DATETIME,
   id_wp INT,
   id_element INT,
   id_blabo VARCHAR(50),
   Resultat DECIMAL(15,2),
   Qc_satatus VARCHAR(50),
   created_by VARCHAR(50),
   creation_date DATETIME,
   id_labo VARCHAR(50) NOT NULL,
   id_wp_1 INT NOT NULL,
   id_colline INT NOT NULL,
   PRIMARY KEY(Datetime, id_wp, id_element, id_blabo),
   FOREIGN KEY(id_labo) REFERENCES laboratory_details(id_labo),
   FOREIGN KEY(id_wp_1, id_colline) REFERENCES water_point(id_wp, id_colline)
);

CREATE TABLE id_element(
   Id_element INT,
   name_element VARCHAR(50),
   code_element INT,
   type_element VARCHAR(50),
   Classe_element VARCHAR(50),
   scale DECIMAL(15,2),
   unit VARCHAR(50),
   value_type VARCHAR(50),
   lower_limit DECIMAL(15,2),
   upper_limit VARCHAR(50),
   description VARCHAR(50),
   Datetime DATETIME NOT NULL,
   id_wp INT NOT NULL,
   id_element_1 INT NOT NULL,
   id_blabo VARCHAR(50) NOT NULL,
   PRIMARY KEY(Id_element),
   FOREIGN KEY(Datetime, id_wp, id_element_1, id_blabo) REFERENCES mesurements_details(Datetime, id_wp, id_element, id_blabo)
);