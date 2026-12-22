<<<<<<< HEAD
/*
SQLyog Community v13.1.5  (64 bit)
MySQL - 8.1.0 : Database - pawhavendb
*********************************************************************
*/

/*!40101 SET NAMES utf8 */;

/*!40101 SET SQL_MODE=''*/;

/*!40014 SET @OLD_UNIQUE_CHECKS=@@UNIQUE_CHECKS, UNIQUE_CHECKS=0 */;
/*!40014 SET @OLD_FOREIGN_KEY_CHECKS=@@FOREIGN_KEY_CHECKS, FOREIGN_KEY_CHECKS=0 */;
/*!40101 SET @OLD_SQL_MODE=@@SQL_MODE, SQL_MODE='NO_AUTO_VALUE_ON_ZERO' */;
/*!40111 SET @OLD_SQL_NOTES=@@SQL_NOTES, SQL_NOTES=0 */;
CREATE DATABASE /*!32312 IF NOT EXISTS*/`pawhavendb` /*!40100 DEFAULT CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci */ /*!80016 DEFAULT ENCRYPTION='N' */;

USE `pawhavendb`;

/*Table structure for table `adopters` */

DROP TABLE IF EXISTS `adopters`;

CREATE TABLE `adopters` (
  `AdopterId` varchar(20) NOT NULL,
  `UserId` varchar(20) DEFAULT NULL,
  `FullName` varchar(150) NOT NULL,
  `ContactNumber` varchar(30) NOT NULL,
  `Address` varchar(255) NOT NULL,
  `HomeEnvironmentNotes` varchar(400) DEFAULT NULL,
  PRIMARY KEY (`AdopterId`),
  KEY `FK_Adopters_Users` (`UserId`),
  CONSTRAINT `FK_Adopters_Users` FOREIGN KEY (`UserId`) REFERENCES `users` (`UserId`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

/*Data for the table `adopters` */

insert  into `adopters`(`AdopterId`,`UserId`,`FullName`,`ContactNumber`,`Address`,`HomeEnvironmentNotes`) values 
('ADP-101',NULL,'Maria Clara Santos','0917-452-8891','Apokon, Tagum City, Davao del Norte','Indoor condo living; verified pet-friendly residence.'),
('ADP-102',NULL,'Juan Miguel Reyes','0928-310-7742','Magugpo Poblacion, Tagum City','Has a fenced backyard and prior experience caring for large dogs.'),
('ADP-103','USR001','Xandra Rendon','09606674624','Tagum','Big backyard');

/*Table structure for table `adoptions` */

DROP TABLE IF EXISTS `adoptions`;

CREATE TABLE `adoptions` (
  `AdoptionId` varchar(20) NOT NULL,
  `AnimalId` varchar(20) NOT NULL,
  `AdopterId` varchar(20) NOT NULL,
  `AdoptionDate` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP,
  `Status` varchar(20) NOT NULL,
  `Notes` varchar(500) DEFAULT NULL,
  PRIMARY KEY (`AdoptionId`),
  KEY `FK_Adoptions_Animals` (`AnimalId`),
  KEY `FK_Adoptions_Adopters` (`AdopterId`),
  CONSTRAINT `FK_Adoptions_Adopters` FOREIGN KEY (`AdopterId`) REFERENCES `adopters` (`AdopterId`),
  CONSTRAINT `FK_Adoptions_Animals` FOREIGN KEY (`AnimalId`) REFERENCES `animals` (`AnimalId`),
  CONSTRAINT `adoptions_chk_1` CHECK ((`Status` in (_utf8mb3'Pending',_utf8mb3'Approved',_utf8mb3'Completed',_utf8mb3'Cancelled')))
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

/*Data for the table `adoptions` */

insert  into `adoptions`(`AdoptionId`,`AnimalId`,`AdopterId`,`AdoptionDate`,`Status`,`Notes`) values 
('TRX-1001','PH-006','ADP-101','2026-11-12 00:00:00','Completed','Completed home visit and signed adoption agreement.'),
('TRX-1002','PH-002','ADP-101','2026-11-22 00:00:00','Approved','Indoor condo living; verified pet-friendly residence.'),
('TRX-1003','PH-003','ADP-102','2026-11-26 00:00:00','Pending','Has a fenced backyard and prior experience caring for large dogs.'),
('TRX-1004','PH-002','ADP-103','2026-12-01 04:13:27','Pending','Big backyard');

/*Table structure for table `animals` */

DROP TABLE IF EXISTS `animals`;

CREATE TABLE `animals` (
  `AnimalId` varchar(20) NOT NULL,
  `AnimalType` varchar(10) NOT NULL,
  `Name` varchar(100) NOT NULL,
  `Species` varchar(50) NOT NULL,
  `Breed` varchar(100) NOT NULL,
  `Age` int NOT NULL,
  `Gender` varchar(20) NOT NULL,
  `Status` varchar(20) NOT NULL,
  `HealthNotes` varchar(500) DEFAULT NULL,
  `DateAdmitted` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP,
  `DogSize` varchar(30) DEFAULT NULL,
  `CatColor` varchar(60) DEFAULT NULL,
  PRIMARY KEY (`AnimalId`),
  CONSTRAINT `animals_chk_1` CHECK ((`AnimalType` in (_utf8mb3'Dog',_utf8mb3'Cat'))),
  CONSTRAINT `animals_chk_2` CHECK ((`Age` >= 0)),
  CONSTRAINT `animals_chk_3` CHECK ((`Status` in (_utf8mb3'Available',_utf8mb3'UnderCare',_utf8mb3'Adopted')))
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

/*Data for the table `animals` */

insert  into `animals`(`AnimalId`,`AnimalType`,`Name`,`Species`,`Breed`,`Age`,`Gender`,`Status`,`HealthNotes`,`DateAdmitted`,`DogSize`,`CatColor`) values 
('PH-001','Dog','Brownie','Dog','Aspin (Philippine Native)',2,'Male','Available','Fully vaccinated (5-in-1 & Anti-Rabies), dewormed, friendly with kids.','2026-10-12 00:00:00','Medium',NULL),
('PH-002','Cat','Mochi','Cat','Puspin / Domestic Shorthair',1,'Female','Available','Dewormed, litter-trained, playful and affectionate.','2026-10-18 00:00:00',NULL,'Orange Tabby'),
('PH-003','Dog','Buddy','Dog','Golden Retriever Mix',3,'Male','Available','Neutered, energetic, loves walking and playing fetch.','2026-10-25 00:00:00','Large',NULL),
('PH-004','Cat','Ginger','Cat','Tabby Mix',1,'Male','UnderCare','Recovering from mild skin allergy; scheduled for final checkup.','2026-11-02 00:00:00',NULL,'Orange Tabby'),
('PH-005','Dog','Kobe','Dog','Beagle Mix',2,'Male','Available','Vaccinated, microchipped, great for apartment or house.','2026-11-08 00:00:00','Small',NULL),
('PH-006','Cat','Luna','Cat','Siamese Mix',2,'Female','Adopted','Spayed and vaccinated. Happily adopted by a Tagum City family.','2026-11-01 00:00:00',NULL,'Cream & Seal Point');

/*Table structure for table `users` */

DROP TABLE IF EXISTS `users`;

CREATE TABLE `users` (
  `UserId` varchar(20) NOT NULL,
  `LastName` varchar(100) NOT NULL,
  `FirstName` varchar(100) NOT NULL,
  `Birthday` varchar(20) NOT NULL,
  `Gender` varchar(30) NOT NULL,
  `ContactNumber` varchar(30) DEFAULT NULL,
  `Address` varchar(255) DEFAULT NULL,
  `Email` varchar(150) NOT NULL,
  `PasswordHash` varchar(255) NOT NULL,
  `Role` varchar(20) NOT NULL,
  PRIMARY KEY (`UserId`),
  UNIQUE KEY `Email` (`Email`),
  CONSTRAINT `users_chk_1` CHECK ((`Role` in (_utf8mb3'Admin',_utf8mb3'Adopter')))
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

/*Data for the table `users` */

insert  into `users`(`UserId`,`LastName`,`FirstName`,`Birthday`,`Gender`,`ContactNumber`,`Address`,`Email`,`PasswordHash`,`Role`) values 
('ADM001','Rendon','Jean Xandra M.','01/01/2005','Female','0917-884-2026','Tagum City, Davao del Norte','admin@pawhaven.ph','1F972FB48B9278DBFC5E6E04B8C2B8FFB24097A2E1D88F26E7A09A618C766377','Admin'),
('USR001','Rendon','Xandra','01/01/2000','Prefer not to say','09606674624','Tagum','rendonxandra@gmail.com','B381C6EB72BD1B60AD8F250268C50C16FB62632719AC3271A2FB37253B45C301','Adopter');

/*!40101 SET SQL_MODE=@OLD_SQL_MODE */;
/*!40014 SET FOREIGN_KEY_CHECKS=@OLD_FOREIGN_KEY_CHECKS */;
/*!40014 SET UNIQUE_CHECKS=@OLD_UNIQUE_CHECKS */;
/*!40111 SET SQL_NOTES=@OLD_SQL_NOTES */;
=======
/*
SQLyog Community v13.1.5  (64 bit)
MySQL - 8.1.0 : Database - pawhavendb
*********************************************************************
*/

/*!40101 SET NAMES utf8 */;

/*!40101 SET SQL_MODE=''*/;

/*!40014 SET @OLD_UNIQUE_CHECKS=@@UNIQUE_CHECKS, UNIQUE_CHECKS=0 */;
/*!40014 SET @OLD_FOREIGN_KEY_CHECKS=@@FOREIGN_KEY_CHECKS, FOREIGN_KEY_CHECKS=0 */;
/*!40101 SET @OLD_SQL_MODE=@@SQL_MODE, SQL_MODE='NO_AUTO_VALUE_ON_ZERO' */;
/*!40111 SET @OLD_SQL_NOTES=@@SQL_NOTES, SQL_NOTES=0 */;
CREATE DATABASE /*!32312 IF NOT EXISTS*/`pawhavendb` /*!40100 DEFAULT CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci */ /*!80016 DEFAULT ENCRYPTION='N' */;

USE `pawhavendb`;

/*Table structure for table `adopters` */

DROP TABLE IF EXISTS `adopters`;

CREATE TABLE `adopters` (
  `AdopterId` varchar(20) NOT NULL,
  `UserId` varchar(20) DEFAULT NULL,
  `FullName` varchar(150) NOT NULL,
  `ContactNumber` varchar(30) NOT NULL,
  `Address` varchar(255) NOT NULL,
  `HomeEnvironmentNotes` varchar(400) DEFAULT NULL,
  PRIMARY KEY (`AdopterId`),
  KEY `FK_Adopters_Users` (`UserId`),
  CONSTRAINT `FK_Adopters_Users` FOREIGN KEY (`UserId`) REFERENCES `users` (`UserId`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

/*Data for the table `adopters` */

insert  into `adopters`(`AdopterId`,`UserId`,`FullName`,`ContactNumber`,`Address`,`HomeEnvironmentNotes`) values 
('ADP-101',NULL,'Maria Clara Santos','0917-452-8891','Apokon, Tagum City, Davao del Norte','Indoor condo living; verified pet-friendly residence.'),
('ADP-102',NULL,'Juan Miguel Reyes','0928-310-7742','Magugpo Poblacion, Tagum City','Has a fenced backyard and prior experience caring for large dogs.'),
('ADP-103','USR001','Xandra Rendon','09606674624','Tagum','Big backyard');

/*Table structure for table `adoptions` */

DROP TABLE IF EXISTS `adoptions`;

CREATE TABLE `adoptions` (
  `AdoptionId` varchar(20) NOT NULL,
  `AnimalId` varchar(20) NOT NULL,
  `AdopterId` varchar(20) NOT NULL,
  `AdoptionDate` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP,
  `Status` varchar(20) NOT NULL,
  `Notes` varchar(500) DEFAULT NULL,
  PRIMARY KEY (`AdoptionId`),
  KEY `FK_Adoptions_Animals` (`AnimalId`),
  KEY `FK_Adoptions_Adopters` (`AdopterId`),
  CONSTRAINT `FK_Adoptions_Adopters` FOREIGN KEY (`AdopterId`) REFERENCES `adopters` (`AdopterId`),
  CONSTRAINT `FK_Adoptions_Animals` FOREIGN KEY (`AnimalId`) REFERENCES `animals` (`AnimalId`),
  CONSTRAINT `adoptions_chk_1` CHECK ((`Status` in (_utf8mb3'Pending',_utf8mb3'Approved',_utf8mb3'Completed',_utf8mb3'Cancelled')))
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

/*Data for the table `adoptions` */

insert  into `adoptions`(`AdoptionId`,`AnimalId`,`AdopterId`,`AdoptionDate`,`Status`,`Notes`) values 
('TRX-1001','PH-006','ADP-101','2026-11-12 00:00:00','Completed','Completed home visit and signed adoption agreement.'),
('TRX-1002','PH-002','ADP-101','2026-11-22 00:00:00','Approved','Indoor condo living; verified pet-friendly residence.'),
('TRX-1003','PH-003','ADP-102','2026-11-26 00:00:00','Pending','Has a fenced backyard and prior experience caring for large dogs.'),
('TRX-1004','PH-002','ADP-103','2026-12-01 04:13:27','Pending','Big backyard');

/*Table structure for table `animals` */

DROP TABLE IF EXISTS `animals`;

CREATE TABLE `animals` (
  `AnimalId` varchar(20) NOT NULL,
  `AnimalType` varchar(10) NOT NULL,
  `Name` varchar(100) NOT NULL,
  `Species` varchar(50) NOT NULL,
  `Breed` varchar(100) NOT NULL,
  `Age` int NOT NULL,
  `Gender` varchar(20) NOT NULL,
  `Status` varchar(20) NOT NULL,
  `HealthNotes` varchar(500) DEFAULT NULL,
  `DateAdmitted` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP,
  `DogSize` varchar(30) DEFAULT NULL,
  `CatColor` varchar(60) DEFAULT NULL,
  PRIMARY KEY (`AnimalId`),
  CONSTRAINT `animals_chk_1` CHECK ((`AnimalType` in (_utf8mb3'Dog',_utf8mb3'Cat'))),
  CONSTRAINT `animals_chk_2` CHECK ((`Age` >= 0)),
  CONSTRAINT `animals_chk_3` CHECK ((`Status` in (_utf8mb3'Available',_utf8mb3'UnderCare',_utf8mb3'Adopted')))
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

/*Data for the table `animals` */

insert  into `animals`(`AnimalId`,`AnimalType`,`Name`,`Species`,`Breed`,`Age`,`Gender`,`Status`,`HealthNotes`,`DateAdmitted`,`DogSize`,`CatColor`) values 
('PH-001','Dog','Brownie','Dog','Aspin (Philippine Native)',2,'Male','Available','Fully vaccinated (5-in-1 & Anti-Rabies), dewormed, friendly with kids.','2026-10-12 00:00:00','Medium',NULL),
('PH-002','Cat','Mochi','Cat','Puspin / Domestic Shorthair',1,'Female','Available','Dewormed, litter-trained, playful and affectionate.','2026-10-18 00:00:00',NULL,'Orange Tabby'),
('PH-003','Dog','Buddy','Dog','Golden Retriever Mix',3,'Male','Available','Neutered, energetic, loves walking and playing fetch.','2026-10-25 00:00:00','Large',NULL),
('PH-004','Cat','Ginger','Cat','Tabby Mix',1,'Male','UnderCare','Recovering from mild skin allergy; scheduled for final checkup.','2026-11-02 00:00:00',NULL,'Orange Tabby'),
('PH-005','Dog','Kobe','Dog','Beagle Mix',2,'Male','Available','Vaccinated, microchipped, great for apartment or house.','2026-11-08 00:00:00','Small',NULL),
('PH-006','Cat','Luna','Cat','Siamese Mix',2,'Female','Adopted','Spayed and vaccinated. Happily adopted by a Tagum City family.','2026-11-01 00:00:00',NULL,'Cream & Seal Point');

/*Table structure for table `users` */

DROP TABLE IF EXISTS `users`;

CREATE TABLE `users` (
  `UserId` varchar(20) NOT NULL,
  `LastName` varchar(100) NOT NULL,
  `FirstName` varchar(100) NOT NULL,
  `Birthday` varchar(20) NOT NULL,
  `Gender` varchar(30) NOT NULL,
  `ContactNumber` varchar(30) DEFAULT NULL,
  `Address` varchar(255) DEFAULT NULL,
  `Email` varchar(150) NOT NULL,
  `PasswordHash` varchar(255) NOT NULL,
  `Role` varchar(20) NOT NULL,
  PRIMARY KEY (`UserId`),
  UNIQUE KEY `Email` (`Email`),
  CONSTRAINT `users_chk_1` CHECK ((`Role` in (_utf8mb3'Admin',_utf8mb3'Adopter')))
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

/*Data for the table `users` */

insert  into `users`(`UserId`,`LastName`,`FirstName`,`Birthday`,`Gender`,`ContactNumber`,`Address`,`Email`,`PasswordHash`,`Role`) values 
('ADM001','Rendon','Jean Xandra M.','01/01/2005','Female','0917-884-2026','Tagum City, Davao del Norte','admin@pawhaven.ph','1F972FB48B9278DBFC5E6E04B8C2B8FFB24097A2E1D88F26E7A09A618C766377','Admin'),
('USR001','Rendon','Xandra','01/01/2000','Prefer not to say','09606674624','Tagum','rendonxandra@gmail.com','B381C6EB72BD1B60AD8F250268C50C16FB62632719AC3271A2FB37253B45C301','Adopter');

/*!40101 SET SQL_MODE=@OLD_SQL_MODE */;
/*!40014 SET FOREIGN_KEY_CHECKS=@OLD_FOREIGN_KEY_CHECKS */;
/*!40014 SET UNIQUE_CHECKS=@OLD_UNIQUE_CHECKS */;
/*!40111 SET SQL_NOTES=@OLD_SQL_NOTES */;
>>>>>>> origin/main
