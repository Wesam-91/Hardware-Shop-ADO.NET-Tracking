USE CHIPS;
CREATE TABLE Manufacturer (
    Manufacturer_ID INT PRIMARY KEY,
    Name VARCHAR(255),
    Country VARCHAR(100)
);
CREATE TABLE Address (
	Manufacturer_ID INT,
	Address NVARCHAR(255),
	PRIMARY KEY (Manufacturer_ID, Address),
	FOREIGN KEY (Manufacturer_ID) REFERENCES Manufacturer(Manufacturer_ID) ON DELETE CASCADE
);

CREATE TABLE Package (
    Package_ID INT PRIMARY KEY,
    Number_of_Pins INT,
    Package_Type VARCHAR(100),
    Mounting_Style VARCHAR(100)
);
CREATE TABLE Protocol (
	Protocol_ID INT PRIMARY KEY,
	Name VARCHAR(255),
	Protocol_Type VARCHAR(100),
	Max_Clock DECIMAL(15, 0)
)
CREATE TABLE COMPONENT (
	Component_ID INT PRIMARY KEY,
	Name VARCHAR(255),
	Type VARCHAR(255),
	Impedance DECIMAL(10, 1),
	Material VARCHAR(100),
	Minimum_Voltage DECIMAL(10,1),
	Maximum_Voltage DECIMAL(10,1),
	Max_Clock DECIMAL(15, 0),
	Price DECIMAL(10,1) CHECK (PRICE >=0)
)
CREATE TABLE PROCESSOR (
	Processor_ID INT PRIMARY KEY,
	Name VARCHAR(255),
	Price DECIMAL(10,1) CHECK (PRICE >=0),
	Architecture VARCHAR(100),
	Core_Count INT,
	Base_Clock DECIMAL(15, 0),
	Minimum_Voltage DECIMAL(10,1),
	Maximum_Voltage DECIMAL(10,1),
	Max_Clock DECIMAL(15, 0),	
	max_temperature INT,
	Quantity INT CHECK (QUANTITY >= 0),
	Manufacturer_ID INT,
	FOREIGN KEY (Manufacturer_ID) REFERENCES Manufacturer(Manufacturer_ID) ON DELETE CASCADE
);
CREATE TABLE IC (
	IC_ID INT PRIMARY KEY,
	Name VARCHAR(255),
	Type VARCHAR(255),
	Technology VARCHAR(100),
	Price DECIMAL(10,1) CHECK (PRICE >= 0),
	Minimum_Voltage DECIMAL(10,1),
	Maximum_Voltage DECIMAL(10,1),
	Max_Clock DECIMAL(15, 0),	
	Datasheet VARCHAR(255),
	Manufacturer_ID INT,
	FOREIGN KEY (Manufacturer_ID) REFERENCES Manufacturer(Manufacturer_ID) ON DELETE CASCADE
);
CREATE TABLE IC_PACKAGE (
	IC_ID INT,
	Package_ID INT,
	Quantity INT CHECK (QUANTITY >= 0),
	max_temperature INT,
	PRIMARY KEY (IC_ID,Package_ID),
	FOREIGN KEY (IC_ID) REFERENCES IC(IC_ID) ON DELETE CASCADE,
	FOREIGN KEY (Package_ID) REFERENCES Package(Package_ID) ON DELETE CASCADE
)
CREATE TABLE PROCESSOR_PROTOCOL (
	Processor_ID INT,
	Protocol_ID INT,
	Lane_Count INT,
	PRIMARY KEY (Processor_ID,Protocol_ID),
	FOREIGN KEY (Processor_ID) REFERENCES Processor(Processor_ID)ON DELETE CASCADE,
	FOREIGN KEY (Protocol_ID) REFERENCES Protocol(Protocol_ID) ON DELETE CASCADE
)
CREATE TABLE COMPONENT_PACKAGE (
	Component_ID INT,
	Package_ID INT,
	Quantity INT CHECK (QUANTITY >= 0),
	max_temperature INT,
	PRIMARY KEY (Component_ID,Package_ID),
	FOREIGN KEY (Component_ID) REFERENCES Component(Component_ID) ON DELETE CASCADE,
	FOREIGN KEY (Package_ID) REFERENCES Package(Package_ID) ON DELETE CASCADE
)

INSERT INTO Manufacturer (Manufacturer_ID, Name, Country) VALUES
(1, 'SICO Technology', 'Egypt'),
(2, 'Banha Electronics (Company 144)', 'Egypt'),
(3, 'El-Sewedy Electrometer', 'Egypt');

INSERT INTO Package (Package_ID, Number_of_Pins, Package_Type, Mounting_Style) VALUES
(1, 8, 'DIP-8', 'Through-Hole'),
(2, 3, 'TO-220', 'Through-Hole'),
(3, 32, 'TQFP-32', 'Surface Mount'),
(4, 2, 'Axial', 'Through-Hole');

INSERT INTO Protocol (Protocol_ID, Name, Protocol_Type, Max_Clock) VALUES
(1, 'I2C', 'Serial', 400000), 
(2, 'SPI', 'Serial', 10000000), 
(3, 'UART', 'Serial', 10000); 

INSERT INTO Address (Manufacturer_ID, Address) VALUES
(1, N'المنطقة التكنولوجية، أسيوط الجديدة'),
(1, N'Alexendaria desert road'),
(2, N'طريق القاهرة الإسكندرية الزراعي، بنها'), 
(2, N'asuit technolgical zone'),
(3, N'المنطقة الصناعية، السادس من أكتوبر'),
(3, N'asuit technolgical zone');


INSERT INTO COMPONENT (Component_ID, Name, Type, Impedance, Material, Minimum_Voltage, Maximum_Voltage, Max_Clock, Price) VALUES
(1, 'Ceramic Capacitor 104uF', 'Capacitor', 0.000104, 'Ceramic', 0.0, 50.0, 0.0, 2.5),
(2, 'Resistor 10k Ohm 1/4W', 'Resistor', 10000.0, 'Carbon Film', 0.0, 250.0, 0.0, 0.5),
(3, 'Inductor 10uH', 'Inductor', 0.00001, 'Ferrite', 0.0, 50.0, 0.0, 5.0);


INSERT INTO PROCESSOR (Processor_ID, Name, Price, Architecture, Core_Count, Base_Clock, Minimum_Voltage, Maximum_Voltage, Max_Clock, max_temperature, Quantity, Manufacturer_ID) VALUES
(1, 'ATmega328P', 150.0, 'AVR 8-bit', 1, 16000000, 1.8, 5.5, 2000000.0, 85, 100, 1),
(2, 'ESP32-WROOM-32', 250.0, 'Xtensa Dual-Core', 2, 24000000, 3.0, 3.6, 24000000.0, 85, 50, 1),
(3, 'STM32F103C8T6', 120.0, 'ARM Cortex-M3', 1, 72000.0, 2.0, 3.6, 72000.0, 85, 200, 2);


INSERT INTO IC (IC_ID, Name, Type, Technology, Price, Minimum_Voltage, Maximum_Voltage, Max_Clock, Datasheet, Manufacturer_ID) VALUES
(1, 'NE555', 'Timer', 'Bipolar', 15.0, 4.5, 15.0, 0.5, 'https://www.ti.com/lit/ds/symlink/ne555.pdf', 2),
(2, 'LM317', 'Voltage Regulator', 'Linear', 20.0, 3.0, 40.0, 0.0, 'https://www.ti.com/lit/ds/symlink/lm317.pdf', 3),
(3, 'L298N', 'Motor Driver', 'Bipolar', 45.0, 4.5, 46.0, 0.0, 'https://www.st.com/resource/en/datasheet/l298.pdf', 2);


INSERT INTO IC_PACKAGE (IC_ID, Package_ID, Quantity, max_temperature) VALUES
(1, 1, 500, 125), 
(2, 2, 300, 150), 
(3, 1, 150, 130); 

INSERT INTO PROCESSOR_PROTOCOL (Processor_ID, Protocol_ID, Lane_Count) VALUES
(1, 1, 1), 
(1, 2, 1),
(2, 3, 3); 


INSERT INTO COMPONENT_PACKAGE (Component_ID, Package_ID, Quantity, max_temperature) VALUES
(1, 4, 1000, 85),  
(2, 4, 5000, 125), 
(3, 4, 500, 105);  

