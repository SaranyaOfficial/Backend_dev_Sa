using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuiltTracker.Data.Migrations
{
    public partial class CountryStateData : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            

            migrationBuilder.InsertData(
                table: "Country",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 2, "Canada" },
                    { 3, "Argentina" },
                    { 4, "Australia" },
                    { 5, "Austria" },
                    { 6, "Bangladesh" },
                    { 7, "Belgium" },
                    { 8, "Brazil" },
                    { 9, "Chile" },
                    { 10, "China" },
                    { 11, "Colombia" },
                    { 12, "Croatia" },
                    { 13, "Czech Republic" },
                    { 14, "Denmark" },
                    { 15, "Egypt" },
                    { 16, "France" },
                    { 17, "Finland" },
                    { 18, "Germany" },
                    { 19, "Hong Kong" },
                    { 20, "India" },
                    { 21, "Indonesia" },
                    { 22, "Iran" },
                    { 23, "Ireland" },
                    { 24, "Israel" },
                    { 25, "Italy" },
                    { 26, "Japan" },
                    { 27, "Malaysia" },
                    { 28, "Mexico" },
                    { 29, "Netherlands" },
                    { 30, "New Zealand" },
                    { 31, "Nigeria" },
                    { 32, "Norway" },
                    { 33, "Pakistan" },
                    { 34, "Panama" },
                    { 35, "Peru" },
                    { 36, "Philippines" },
                    { 37, "Poland" },
                    { 38, "Portugal" },
                    { 39, "Romania" },
                    { 40, "Russia" },
                    { 41, "Saudi Arabia" },
                    { 42, "Singapore" },
                    { 43, "South Africa" }
                });

            migrationBuilder.InsertData(
                table: "Country",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 44, "Spain" },
                    { 45, "South Korea" },
                    { 46, "Sweden" },
                    { 47, "Switzerland" },
                    { 48, "Thailand" },
                    { 49, "Turkey" },
                    { 50, "United Arab Emirate" },
                    { 51, "United Kingdom (UK)" },
                    { 52, "Vietnam" }
                });

            migrationBuilder.InsertData(
                table: "States",
                columns: new[] { "Id", "CountryId", "Name" },
                values: new object[,]
                {
                    { 51, 2, "Alberta" },
                    { 52, 2, "British Columbia" },
                    { 53, 2, "Manitoba" },
                    { 54, 2, "New Brunswick" },
                    { 55, 2, "Newfoundland and Labrador" },
                    { 56, 2, "Northwest Territories" },
                    { 57, 2, "Nova Scotia" },
                    { 58, 2, "Nunavut" },
                    { 59, 2, "Ontario" },
                    { 60, 2, "Prince Edward Island" },
                    { 61, 2, "Quebec" },
                    { 62, 2, "Saskatchewan" },
                    { 63, 2, "Yukon" },
                    { 64, 3, "Buenos Aires" },
                    { 65, 3, "Catamarca" },
                    { 66, 3, "Chaco" },
                    { 67, 3, "Chubut" },
                    { 68, 3, "Ciudad Autónoma de Buenos Aires" },
                    { 69, 3, "Corrientes" },
                    { 70, 3, "Córdoba" },
                    { 71, 3, "Entre Ríos" },
                    { 72, 3, "Formosa" },
                    { 73, 3, "Jujuy" },
                    { 74, 3, "La Pampa" },
                    { 75, 3, "La Rioja" },
                    { 76, 3, "Mendoza" },
                    { 77, 3, "Misiones" },
                    { 78, 3, "Neuquén" },
                    { 79, 3, "Río Negro" },
                    { 80, 3, "Salta" },
                    { 81, 3, "San Juan" },
                    { 82, 3, "San Luis" },
                    { 83, 3, "Santa Cruz" },
                    { 84, 3, "Santa Fe" },
                    { 85, 3, "Santiago del Estero" },
                    { 86, 3, "Tierra del Fuego" },
                    { 87, 3, "Tucumán" },
                    { 88, 4, "Australian Capital Territory" },
                    { 89, 4, "New South Wales" },
                    { 90, 4, "Northern Territory" },
                    { 91, 4, "Queensland" },
                    { 92, 4, "South Australia" }
                });

            migrationBuilder.InsertData(
                table: "States",
                columns: new[] { "Id", "CountryId", "Name" },
                values: new object[,]
                {
                    { 93, 4, "Tasmania" },
                    { 94, 4, "Victoria" },
                    { 95, 4, "Western Australia" },
                    { 96, 5, "Burgenland" },
                    { 97, 5, "Carinthia" },
                    { 98, 5, "Lower Austria" },
                    { 99, 5, "Salzburg" },
                    { 100, 5, "Styria" },
                    { 101, 5, "Tyrol" },
                    { 102, 5, "Upper Austria" },
                    { 103, 5, "Vienna" },
                    { 104, 5, "Vorarlberg" },
                    { 105, 6, "Bagerhat District" },
                    { 106, 6, "Bahadia" },
                    { 107, 6, "Bandarban District" },
                    { 108, 6, "Barisal District" },
                    { 109, 6, "Barisal Division" },
                    { 110, 6, "Bhola District" },
                    { 111, 6, "Bogra District" },
                    { 112, 6, "Brahmanbaria District" },
                    { 113, 5, "Chandpur District" },
                    { 114, 6, "Chapai Nawabganj District" },
                    { 115, 6, "Chittagong District" },
                    { 116, 6, "Chittagong Division" },
                    { 117, 6, "Chuadanga Distric" },
                    { 118, 6, "Comilla District" },
                    { 119, 6, "Cox's Bazar District" },
                    { 120, 6, "Dhaka District" },
                    { 121, 6, "Dhaka Division" },
                    { 122, 6, "Dinajpur District" },
                    { 123, 6, "Faridpur District" },
                    { 124, 6, "Feni District" },
                    { 125, 6, "Gaibandha District" },
                    { 126, 6, "Gazipur District" },
                    { 127, 6, "Gopalganj District" },
                    { 128, 6, "Habiganj District" },
                    { 129, 6, "Jamalpur District" },
                    { 130, 6, "Jessore District" },
                    { 131, 6, "Jhalokati District" },
                    { 132, 6, "Jhenaidah District" },
                    { 133, 6, "Joypurhat District" },
                    { 134, 6, "Khagrachari District" }
                });

            migrationBuilder.InsertData(
                table: "States",
                columns: new[] { "Id", "CountryId", "Name" },
                values: new object[,]
                {
                    { 135, 6, "Khulna District" },
                    { 136, 6, "Khulna Division" },
                    { 137, 6, "Kishoreganj District" },
                    { 138, 6, "Kurigram District" },
                    { 139, 6, "Kushtia District" },
                    { 140, 6, "Lakshmipur District" },
                    { 141, 6, "Lalmonirhat District" },
                    { 142, 6, "Madaripur District" },
                    { 143, 6, "Meherpur District" },
                    { 144, 6, "Moulvibazar District" },
                    { 145, 6, "Munshiganj District" },
                    { 146, 6, "Mymensingh District" },
                    { 147, 6, "Mymensingh Division" },
                    { 148, 6, "Naogaon District" },
                    { 149, 6, "Narail District" },
                    { 150, 6, "Narayanganj District" },
                    { 151, 6, "Natore District" },
                    { 152, 6, "Netrokona District" },
                    { 153, 6, "Nilphamari District" },
                    { 154, 6, "Noakhali District" },
                    { 155, 6, "Pabna District" },
                    { 156, 6, "Panchagarh District" },
                    { 157, 6, "Patuakhali District" },
                    { 158, 6, "Pirojpur District" },
                    { 159, 6, "Rajbari District" },
                    { 160, 6, "Rajshahi District" },
                    { 161, 6, "Rajshahi Division" },
                    { 162, 6, "Rangamati Hill District" },
                    { 163, 6, "Rangpur District" },
                    { 164, 6, "Rangpur Division" },
                    { 165, 6, "Satkhira District" },
                    { 166, 6, "Shariatpur District" },
                    { 167, 6, "Sherpur District" },
                    { 168, 6, "Sirajganj District" },
                    { 169, 6, "Sunamganj District" },
                    { 170, 6, "Sylhet District" },
                    { 171, 6, "Sylhet Division" },
                    { 172, 6, "Tangail District" },
                    { 173, 6, "Thakurgaon District" },
                    { 174, 7, "Antwerp" },
                    { 175, 7, "Brussels-Capital Region" },
                    { 176, 7, "East Flanders" }
                });

            migrationBuilder.InsertData(
                table: "States",
                columns: new[] { "Id", "CountryId", "Name" },
                values: new object[,]
                {
                    { 177, 7, "Flanders" },
                    { 178, 7, "Flemish Brabant" },
                    { 179, 7, "Hainaut" },
                    { 180, 7, "Liège" },
                    { 181, 7, "Limburg" },
                    { 182, 7, "Luxembourg" },
                    { 183, 7, "Namur" },
                    { 184, 7, "Wallonia" },
                    { 185, 7, "Walloon Brabant" },
                    { 186, 7, "West Flanders" },
                    { 187, 8, "Acre" },
                    { 188, 8, "Alagoas" },
                    { 189, 8, "Amapá" },
                    { 190, 8, "Amazonas" },
                    { 191, 8, "Bahia" },
                    { 192, 8, "Ceará" },
                    { 193, 8, "Espírito Santo" },
                    { 194, 8, "Federal District" },
                    { 195, 8, "Goiás" },
                    { 196, 8, "Maranhão" },
                    { 197, 8, "Mato Grosso" },
                    { 198, 8, "Mato Grosso do Sul" },
                    { 199, 8, "Minas Gerais" },
                    { 200, 8, "Pará" },
                    { 201, 8, "Paraíba" },
                    { 202, 8, "Paraná" },
                    { 203, 8, "Pernambuco" },
                    { 204, 8, "Piauí" },
                    { 205, 8, "Rio de Janeiro" },
                    { 206, 8, "Rio Grande do Norte" },
                    { 207, 8, "Rio Grande do Sul" },
                    { 208, 8, "Rondônia" },
                    { 209, 8, "Roraima" },
                    { 210, 8, "Santa Catarina" },
                    { 211, 8, "São Paulo" },
                    { 212, 8, "Sergipe" },
                    { 213, 8, "Antofagasta Region" },
                    { 214, 9, "Araucanía Region" },
                    { 215, 9, "Arica y Parinacota Region" },
                    { 216, 9, "Atacama Region" },
                    { 217, 9, "Aysén Region" },
                    { 218, 9, "Bío Bío Region" }
                });

            migrationBuilder.InsertData(
                table: "States",
                columns: new[] { "Id", "CountryId", "Name" },
                values: new object[,]
                {
                    { 219, 9, "Coquimbo Region" },
                    { 220, 9, "Los Lagos Region" },
                    { 221, 9, "Los Ríos Region" },
                    { 222, 9, "Magellan and the Chilean Antarctic Region" },
                    { 223, 9, "Maule Region" },
                    { 224, 9, "Ñuble Region" },
                    { 225, 9, "O'Higgins" },
                    { 226, 9, "Santiago Metropolitan Region" },
                    { 227, 9, "Tarapacá Region" },
                    { 228, 9, "Valparaíso" },
                    { 229, 10, "Anhui" },
                    { 230, 10, "Beijing" },
                    { 231, 10, "Chongqing" },
                    { 232, 10, "Fujian" },
                    { 233, 10, "Gansu" },
                    { 234, 10, "Guangdong" },
                    { 235, 10, "Guangxi Zhuang Autonomous Region" },
                    { 236, 10, "Guizhou" },
                    { 237, 10, "Hainan" },
                    { 238, 10, "Hebei" },
                    { 239, 10, "Heilongjiang" },
                    { 240, 10, "Henan" },
                    { 241, 10, "Hong Kong" },
                    { 242, 10, "Hubei" },
                    { 243, 10, "Hunan" },
                    { 244, 10, "Inner Mongolia" },
                    { 245, 10, "Jiangsu" },
                    { 246, 10, "Jiangxi" },
                    { 247, 10, "Jilin" },
                    { 248, 10, "Keelung" },
                    { 249, 10, "Liaoning" },
                    { 250, 10, "Macau" },
                    { 251, 10, "Ningxia Hui Autonomous Region" },
                    { 252, 10, "Qinghai" },
                    { 253, 10, "Shaanxi" },
                    { 254, 10, "Shandong" },
                    { 255, 10, "Shanghai" },
                    { 256, 10, "Shanxi" },
                    { 257, 10, "Sichuan" },
                    { 258, 10, "Taiwan Province, People's Republic of China" },
                    { 259, 10, "Tibet Autonomous Region" },
                    { 260, 10, "Xinjiang" }
                });

            migrationBuilder.InsertData(
                table: "States",
                columns: new[] { "Id", "CountryId", "Name" },
                values: new object[,]
                {
                    { 261, 10, "Yunnan" },
                    { 262, 10, "Zhejiang" },
                    { 263, 11, "Amazonas Department" },
                    { 264, 11, "Antioquia Department" },
                    { 265, 11, "Arauca Department" },
                    { 266, 11, "Archipelago of Saint Andréws, Providence and Saint Catalina" },
                    { 267, 11, "Atlántico Department" },
                    { 268, 11, "Bolívar Department" },
                    { 269, 11, "Boyacá Department" },
                    { 270, 11, "Caldas Department" },
                    { 271, 11, "Caquetá Department" },
                    { 272, 11, "Casanare Department" },
                    { 273, 11, "Cauca Department" },
                    { 274, 11, "Cesar Department" },
                    { 275, 11, "Chocó Department" },
                    { 276, 11, "Córdoba Department" },
                    { 277, 11, "Cundinamarca Department" },
                    { 278, 11, "Guainía Department" },
                    { 279, 11, "Guaviare Department" },
                    { 280, 11, "Huila Department" },
                    { 281, 11, "La Guajira Department" },
                    { 282, 11, "Magdalena Department" },
                    { 283, 11, "Meta" },
                    { 284, 11, "Nariño Department" },
                    { 285, 11, "Norte de Santander Department" },
                    { 286, 11, "Putumayo Department" },
                    { 287, 11, "Quindío Department" },
                    { 288, 11, "Risaralda Department" },
                    { 289, 11, "Santander Department" },
                    { 290, 11, "Sucre Department" },
                    { 291, 11, "Tolima Department" },
                    { 292, 11, "Valle del Cauca Department" },
                    { 293, 11, "Vaupés Department" },
                    { 294, 11, "Vichada Department" },
                    { 295, 12, "Bjelovar-Bilogora County" },
                    { 296, 12, "Brod-Posavina County" },
                    { 297, 12, "Dubrovnik-Neretva County" },
                    { 298, 12, "Istria County" },
                    { 299, 12, "Koprivnica-Križevci County" },
                    { 300, 12, "Krapina-Zagorje County" },
                    { 301, 12, "Lika-Senj County" },
                    { 302, 12, "Međimurje County" }
                });

            migrationBuilder.InsertData(
                table: "States",
                columns: new[] { "Id", "CountryId", "Name" },
                values: new object[,]
                {
                    { 303, 12, "Osijek-Baranja County" },
                    { 304, 12, "Požega-Slavonia County" },
                    { 305, 12, "Primorje-Gorski Kotar County" },
                    { 306, 12, "Šibenik-Knin County" },
                    { 307, 12, "Sisak-Moslavina County" },
                    { 308, 12, "Split-Dalmatia County" },
                    { 309, 12, "Varaždin County" },
                    { 310, 12, "Virovitica-Podravina County" },
                    { 311, 12, "Vukovar-Syrmia County" },
                    { 312, 12, "Zadar County" },
                    { 313, 12, "Zagreb" },
                    { 314, 12, "Zagreb County" },
                    { 315, 13, "Benešov District" },
                    { 316, 13, "Beroun District" },
                    { 317, 13, "Blansko District" },
                    { 318, 13, "Břeclav District" },
                    { 319, 13, "Brno-City District" },
                    { 320, 13, "Brno-Country District" },
                    { 321, 13, "Bruntál District" },
                    { 322, 13, "Central Bohemian Region" },
                    { 323, 13, "Česká Lípa District" },
                    { 324, 13, "České Budějovice District" },
                    { 325, 13, "Český Krumlov District" },
                    { 326, 13, "Cheb District" },
                    { 327, 13, "Chomutov District" },
                    { 328, 13, "Chrudim District" },
                    { 329, 13, "Děčín District" },
                    { 330, 13, "Domažlice District" },
                    { 331, 13, "Frýdek-Místek District" },
                    { 332, 13, "Havlíčkův Brod District" },
                    { 333, 13, "Hodonín District" },
                    { 334, 13, "Horní District" },
                    { 335, 13, "Hradec Králové District" },
                    { 336, 13, "Hradec Králové District" },
                    { 337, 13, "Jablonec nad Nisou District" },
                    { 338, 13, "Jeseník District" },
                    { 339, 13, "Jičín District" },
                    { 340, 13, "Jihlava District" },
                    { 341, 13, "Jindřichův Hradec District" },
                    { 342, 13, "Karlovy Vary District" },
                    { 343, 13, "Karlovy Vary Region" },
                    { 344, 13, "Karviná District" }
                });

            migrationBuilder.InsertData(
                table: "States",
                columns: new[] { "Id", "CountryId", "Name" },
                values: new object[,]
                {
                    { 345, 13, "Kladno District" },
                    { 346, 13, "Klatovy District" },
                    { 347, 13, "Kolín District" },
                    { 348, 13, "Kroměříž District" },
                    { 349, 13, "Liberec District" },
                    { 350, 13, "Liberec Region" },
                    { 351, 13, "Litoměřice District" },
                    { 352, 13, "Louny District" },
                    { 353, 13, "Mělník District" },
                    { 354, 13, "Mladá Boleslav District" },
                    { 355, 13, "Moravian-Silesian Region" },
                    { 356, 13, "Most District" },
                    { 357, 13, "Náchod District" },
                    { 358, 13, "Nový Jičín District" },
                    { 359, 13, "Nymburk District" },
                    { 360, 13, "Olomouc District" },
                    { 361, 13, "Olomouc Region" },
                    { 362, 13, "Opava District" },
                    { 363, 13, "Ostrava-City District" },
                    { 364, 13, "Pardubice District" },
                    { 365, 13, "Pardubice Region" },
                    { 366, 13, "Pelhřimov District" },
                    { 367, 13, "Písek District" },
                    { 368, 13, "Plzeň District" },
                    { 369, 13, "Plzeň-City District" },
                    { 370, 13, "Plzeň-North District" },
                    { 371, 13, "Plzeň-South District" },
                    { 372, 13, "Prachatice District" },
                    { 373, 13, "Prague" },
                    { 374, 13, "Prague 1" },
                    { 375, 13, "Prague 2" },
                    { 376, 13, "Prague 3" },
                    { 377, 13, "Prague 4" },
                    { 378, 13, "Prague 5" },
                    { 379, 13, "Prague 6" },
                    { 380, 13, "Prague 7" },
                    { 381, 13, "Prague 8" },
                    { 382, 13, "Prague 9" },
                    { 383, 13, "Prague 10" },
                    { 384, 13, "Prague 11" },
                    { 385, 13, "Prague 12" },
                    { 386, 13, "Prague 13" }
                });

            migrationBuilder.InsertData(
                table: "States",
                columns: new[] { "Id", "CountryId", "Name" },
                values: new object[,]
                {
                    { 387, 13, "Prague 14" },
                    { 388, 13, "Prague 15" },
                    { 389, 13, "Prague 16" },
                    { 390, 13, "Prague-East District" },
                    { 391, 13, "Prague-West District" },
                    { 392, 13, "Přerov District" },
                    { 393, 13, "Příbram District" },
                    { 394, 13, "Prostějov District" },
                    { 395, 13, "Rakovník District" },
                    { 396, 13, "Rokycany District" },
                    { 397, 13, "Rychnov nad Kněžnou District" },
                    { 398, 13, "Semily District" },
                    { 399, 13, "Sokolov District" },
                    { 400, 13, "South Bohemian Region" },
                    { 401, 13, "South Moravian Region" },
                    { 402, 13, "Strakonice District" },
                    { 403, 13, "Šumperk District" },
                    { 404, 13, "Svitavy District" },
                    { 405, 13, "Tábor District" },
                    { 406, 13, "Tachov District" },
                    { 407, 13, "Teplice District" },
                    { 408, 13, "Třebíč District" },
                    { 409, 13, "Trutnov District" },
                    { 410, 13, "Uherské Hradiště District" },
                    { 411, 13, "Ústí nad Labem District" },
                    { 412, 13, "Ústí nad Labem Region" },
                    { 413, 13, "Ústí nad Orlicí District" },
                    { 414, 13, "Vsetín District" },
                    { 415, 13, "Vsetín District" },
                    { 416, 13, "Vysočina District" },
                    { 417, 13, "Žďár nad Sázavou District" },
                    { 418, 13, "Zlín District" },
                    { 419, 13, "Zlín Region" },
                    { 420, 13, "Znojmo District" },
                    { 421, 14, "Capital Region of Denmark" },
                    { 422, 14, "Central Denmark Region" },
                    { 423, 14, "North Denmark Region" },
                    { 424, 14, "Region of Southern Denmark" },
                    { 425, 14, "Region Zealand" },
                    { 426, 15, "Alexandria Governorate" },
                    { 427, 15, "Aswan Governorate" },
                    { 428, 15, "Asyut Governorate" }
                });

            migrationBuilder.InsertData(
                table: "States",
                columns: new[] { "Id", "CountryId", "Name" },
                values: new object[,]
                {
                    { 429, 15, "Beheira Governorate" },
                    { 430, 15, "Beni Suef Governorate" },
                    { 431, 15, "Cairo Governorate" },
                    { 432, 15, "Dakahlia Governorate" },
                    { 433, 15, "Damietta Governorate" },
                    { 434, 15, "Faiyum Governorate" },
                    { 435, 15, "Gharbia Governorate" },
                    { 436, 15, "Giza Governorate" },
                    { 437, 15, "Ismailia Governorate" },
                    { 438, 15, "Kafr el-Sheikh Governorate" },
                    { 439, 15, "Luxor Governorate" },
                    { 440, 15, "Matrouh Governorate" },
                    { 441, 15, "Minya Governorate" },
                    { 442, 15, "Monufia Governorate" },
                    { 443, 15, "New Valley Governorate" },
                    { 444, 15, "North Sinai Governorate" },
                    { 445, 15, "Port Said Governorate" },
                    { 446, 15, "Qalyubia Governorate" },
                    { 447, 15, "Qena Governorate" },
                    { 448, 15, "Red Sea Governorate" },
                    { 449, 15, "Sohag Governorate" },
                    { 450, 15, "South Sinai Governorate" },
                    { 451, 15, "Suez Governorate" },
                    { 452, 16, "Alo" },
                    { 453, 16, "Alsace" },
                    { 454, 16, "Aquitaine" },
                    { 455, 16, "Auvergne" },
                    { 456, 16, "Auvergne-Rhône-Alpes" },
                    { 457, 16, "Bourgogne-Franche-Comté" },
                    { 458, 16, "Brittany" },
                    { 459, 16, "Burgundy" },
                    { 460, 16, "Centre-Val de Loire" },
                    { 461, 16, "Champagne-Ardenne" },
                    { 462, 16, "Corsica" },
                    { 463, 16, "Franche-Comté" },
                    { 464, 16, "French Guiana" },
                    { 465, 16, "French Polynesia" },
                    { 466, 16, "Grand Est" },
                    { 467, 16, "Guadeloupe" },
                    { 468, 16, "Hauts-de-France" },
                    { 469, 16, "Île-de-France" },
                    { 470, 16, "Languedoc-Roussillon" }
                });

            migrationBuilder.InsertData(
                table: "States",
                columns: new[] { "Id", "CountryId", "Name" },
                values: new object[,]
                {
                    { 471, 16, "Limousin" },
                    { 472, 16, "Lorraine" },
                    { 473, 16, "Lower Normandy" },
                    { 474, 16, "Martinique" },
                    { 475, 16, "Mayotte" },
                    { 476, 16, "Nord-Pas-de-Calais" },
                    { 477, 16, "Normandy" },
                    { 478, 16, "Nouvelle-Aquitaine" },
                    { 479, 16, "Occitania" },
                    { 480, 16, "Paris" },
                    { 481, 16, "Pays de la Loire" },
                    { 482, 16, "Picardy" },
                    { 483, 16, "Poitou-Charentes" },
                    { 484, 16, "Provence-Alpes-Côte d'Azur" },
                    { 485, 16, "Réunion" },
                    { 486, 16, "Rhône-Alpes" },
                    { 487, 16, "Saint Barthélemy" },
                    { 488, 16, "Saint Martin" },
                    { 489, 16, "Saint Pierre and Miquelon" },
                    { 490, 16, "Sigave" },
                    { 491, 16, "Upper Normandy" },
                    { 492, 16, "Uvea" },
                    { 493, 16, "Wallis and Futuna" },
                    { 494, 17, "Åland Islands" },
                    { 495, 17, "Central Finland" },
                    { 496, 17, "Central Ostrobothnia" },
                    { 497, 17, "Eastern Finland Province" },
                    { 498, 17, "Finland Proper" },
                    { 499, 17, "Kainuu" },
                    { 500, 17, "Kymenlaakso" },
                    { 501, 17, "Lapland" },
                    { 502, 17, "North Karelia" },
                    { 503, 17, "Northern Ostrobothnia" },
                    { 504, 17, "Northern Savonia" },
                    { 505, 17, "Ostrobothnia" },
                    { 506, 17, "Oulu Province" },
                    { 507, 17, "Päijänne Tavastia" },
                    { 508, 17, "Päijänne Tavastia<" },
                    { 509, 17, "Satakunta" },
                    { 510, 17, "South Karelia" },
                    { 511, 17, "Southern Ostrobothnia" },
                    { 512, 17, "Southern Savonia" }
                });

            migrationBuilder.InsertData(
                table: "States",
                columns: new[] { "Id", "CountryId", "Name" },
                values: new object[,]
                {
                    { 513, 17, "Tavastia Proper" },
                    { 514, 17, "Uusimaa" },
                    { 515, 18, "Baden-Württemberg" },
                    { 516, 18, "Bavaria" },
                    { 517, 18, "Berlin" },
                    { 518, 18, "Brandenburg" },
                    { 519, 18, "Bremen" },
                    { 520, 18, "Hamburg" },
                    { 521, 18, "Hesse" },
                    { 522, 18, "Lower Saxony" },
                    { 523, 18, "Mecklenburg-Vorpommern" },
                    { 524, 18, "North Rhine-Westphalia" },
                    { 525, 18, "Rhineland-Palatinate" },
                    { 526, 18, "Saarland" },
                    { 527, 18, "Saxony" },
                    { 528, 18, "Saxony-Anhalt" },
                    { 529, 18, "Schleswig-Holstein" },
                    { 530, 18, "Thuringia" },
                    { 531, 19, "Central and Western District" },
                    { 532, 19, "Eastern" },
                    { 533, 19, "Islands District" },
                    { 534, 19, "Kowloon City" },
                    { 535, 19, "Kwai Tsing" },
                    { 536, 19, "Kwun Tong" },
                    { 537, 19, "North" },
                    { 538, 19, "Sai Kung District" },
                    { 539, 19, "Sha Tin" },
                    { 540, 19, "Sham Shui Po" },
                    { 541, 19, "Sham Shui Po" },
                    { 542, 19, "Tsuen Wan District" },
                    { 543, 19, "Tuen Mun" },
                    { 544, 19, "Wan Chai" },
                    { 545, 19, "Wong Tai Sin" },
                    { 546, 19, "Yau Tsim Mong" },
                    { 547, 19, "Yuen Long District" },
                    { 548, 20, "Andaman and Nicobar Islands" },
                    { 549, 20, "Andhra Pradesh" },
                    { 550, 20, "Arunachal Pradesh" },
                    { 551, 20, "Assam" },
                    { 552, 20, "Bihar" },
                    { 553, 20, "Chandigarh" },
                    { 554, 20, "Chhattisgarh" }
                });

            migrationBuilder.InsertData(
                table: "States",
                columns: new[] { "Id", "CountryId", "Name" },
                values: new object[,]
                {
                    { 555, 20, "Dadra and Nagar Haveli" },
                    { 556, 20, "Daman and Diu" },
                    { 557, 20, "Delhi" },
                    { 558, 20, "Goa" },
                    { 559, 20, "Gujarat" },
                    { 560, 20, "Haryana" },
                    { 561, 20, "Himachal Pradesh" },
                    { 562, 20, "Jammu and Kashmir" },
                    { 563, 20, "Jharkhand" },
                    { 564, 20, "Karnataka" },
                    { 565, 20, "Kerala" },
                    { 566, 20, "Ladakh" },
                    { 567, 20, "Lakshadweep" },
                    { 568, 20, "Madhya Pradesh" },
                    { 569, 20, "Maharashtra" },
                    { 570, 20, "Manipur" },
                    { 571, 20, "Meghalaya" },
                    { 572, 20, "Mizoram" },
                    { 573, 20, "Nagaland" },
                    { 574, 20, "Odisha" },
                    { 575, 20, "Puducherry" },
                    { 576, 20, "Punjab" },
                    { 577, 20, "Rajasthan" },
                    { 578, 20, "Sikkim" },
                    { 579, 20, "Tamil Nadu" },
                    { 580, 20, "Telangana" },
                    { 581, 20, "Tripura" },
                    { 582, 20, "Uttar Pradesh" },
                    { 583, 20, "Uttarakhand" },
                    { 584, 20, "West Bengal" },
                    { 585, 21, "Aceh" },
                    { 586, 21, "Bali" },
                    { 587, 21, "Bangka Belitung Islands" },
                    { 588, 21, "Banten" },
                    { 589, 21, "Bengkulu" },
                    { 590, 21, "Central Java" },
                    { 591, 21, "Central Kalimantan" },
                    { 592, 21, "Central Sulawesi" },
                    { 593, 21, "East Java" },
                    { 594, 21, "East Kalimantan" },
                    { 595, 21, "East Nusa Tenggara" },
                    { 596, 21, "Gorontalo" }
                });

            migrationBuilder.InsertData(
                table: "States",
                columns: new[] { "Id", "CountryId", "Name" },
                values: new object[,]
                {
                    { 597, 21, "Jakarta" },
                    { 598, 21, "Jambi" },
                    { 599, 21, "Kalimantan" },
                    { 600, 21, "Lampung" },
                    { 601, 21, "Lesser Sunda Islands" },
                    { 602, 21, "Maluku" },
                    { 603, 21, "Maluku Islands" },
                    { 604, 21, "North Kalimantan" },
                    { 605, 21, "North Maluku" },
                    { 606, 21, "North Sulawesi" },
                    { 607, 21, "North Sumatra" },
                    { 608, 21, "Papua" },
                    { 609, 21, "Riau" },
                    { 610, 21, "Riau Islands" },
                    { 611, 21, "South Kalimantan" },
                    { 612, 21, "South Sulawesi" },
                    { 613, 21, "South Sumatra" },
                    { 614, 21, "Southeast Sulawesi" },
                    { 615, 21, "Special Region of Yogyakarta" },
                    { 616, 21, "Sulawesi" },
                    { 617, 21, "Sumatra" },
                    { 618, 21, "West Java" },
                    { 619, 21, "West Nusa Tenggara" },
                    { 620, 21, "West Papua" },
                    { 621, 21, "West Sumatra" },
                    { 622, 22, "Alborz Province" },
                    { 623, 22, "Ardabil Province" },
                    { 624, 22, "Bushehr Province" },
                    { 625, 22, "Chaharmahal and Bakhtiari Province" },
                    { 626, 22, "East Azerbaijan Province" },
                    { 627, 22, "Fars Province" },
                    { 628, 22, "Gilan Province" },
                    { 629, 22, "Golestan Province" },
                    { 630, 22, "Hormozgan Province" },
                    { 631, 22, "Ilam Province" },
                    { 632, 22, "Isfahan Province" },
                    { 633, 22, "Kerman Province" },
                    { 634, 22, "Kermanshah Province" },
                    { 635, 22, "Khuzestan Province" },
                    { 636, 22, "Kohgiluyeh and Boyer-Ahmad Province" },
                    { 637, 22, "Kurdistan Province" },
                    { 638, 22, "Lorestan Province" }
                });

            migrationBuilder.InsertData(
                table: "States",
                columns: new[] { "Id", "CountryId", "Name" },
                values: new object[,]
                {
                    { 639, 22, "Markazi Province" },
                    { 640, 22, "Mazandaran Province" },
                    { 641, 22, "North Khorasan Province" },
                    { 642, 22, "Qazvin Province" },
                    { 643, 22, "Qom Province" },
                    { 644, 22, "Razavi Khorasan Province" },
                    { 645, 22, "Razavi Khorasan Province" },
                    { 646, 22, "Sistan and Baluchestan" },
                    { 647, 22, "South Khorasan Province" },
                    { 648, 22, "Tehran Province" },
                    { 649, 22, "West Azarbaijan Province" },
                    { 650, 22, "Yazd Province" },
                    { 651, 22, "Zanjan Province" },
                    { 652, 23, "County Carlow" },
                    { 653, 23, "County Cavan" },
                    { 654, 23, "County Clare" },
                    { 655, 23, "County Cork" },
                    { 656, 23, "County Donegal" },
                    { 657, 23, "County Dublin" },
                    { 658, 23, "County Galway" },
                    { 659, 23, "County Kerry" },
                    { 660, 23, "County Kildare" },
                    { 661, 23, "County Kilkenny" },
                    { 662, 23, "County Laois" },
                    { 663, 23, "County Limerick" },
                    { 664, 23, "County Longford" },
                    { 665, 23, "County Louth" },
                    { 666, 23, "County Mayo" },
                    { 667, 23, "County Meath" },
                    { 668, 23, "County Monaghan" },
                    { 669, 23, "County Offaly" },
                    { 670, 23, "County Roscommon" },
                    { 671, 23, "County Sligo" },
                    { 672, 23, "County Tipperary" },
                    { 673, 23, "County Waterford" },
                    { 674, 23, "County Westmeath" },
                    { 675, 23, "County Wexford" },
                    { 676, 23, "County Wexford" },
                    { 677, 23, "Leinster" },
                    { 678, 23, "Munster" },
                    { 679, 23, "Ulster" },
                    { 680, 24, "Central District" }
                });

            migrationBuilder.InsertData(
                table: "States",
                columns: new[] { "Id", "CountryId", "Name" },
                values: new object[,]
                {
                    { 681, 24, "Haifa District" },
                    { 682, 24, "Jerusalem District" },
                    { 683, 24, "Northern District" },
                    { 684, 24, "Southern District" },
                    { 685, 24, "Tel Aviv District" },
                    { 686, 25, "Abruzzo" },
                    { 687, 25, "Aosta Valley" },
                    { 688, 25, "Apulia" },
                    { 689, 25, "Basilicata" },
                    { 690, 25, "Benevento Province" },
                    { 691, 25, "Calabria" },
                    { 692, 25, "Campania" },
                    { 693, 25, "Emilia-Romagna" },
                    { 694, 25, "Friuli–Venezia Giulia" },
                    { 695, 25, "Lazio" },
                    { 696, 25, "Libero consorzio comunale di Agrigento" },
                    { 697, 25, "Libero consorzio comunale di Caltanissetta" },
                    { 698, 25, "Libero consorzio comunale di Enna" },
                    { 699, 25, "Libero consorzio comunale di Ragusa" },
                    { 700, 25, "Libero consorzio comunale di Siracusa" },
                    { 701, 25, "Libero consorzio comunale di Trapani" },
                    { 702, 25, "Liguria" },
                    { 703, 25, "Lombardy" },
                    { 704, 25, "Marche" },
                    { 705, 25, "Metropolitan City of Bari" },
                    { 706, 25, "Metropolitan City of Bologna" },
                    { 707, 25, "Metropolitan City of Cagliari" },
                    { 708, 25, "Metropolitan City of Catania" },
                    { 709, 25, "Metropolitan City of Florence" },
                    { 710, 25, "Metropolitan City of Genoa" },
                    { 711, 25, "Metropolitan City of Messina" },
                    { 712, 25, "Metropolitan City of Milan" },
                    { 713, 25, "Metropolitan City of Naples" },
                    { 714, 25, "Metropolitan City of Palermo" },
                    { 715, 25, "Metropolitan City of Reggio Calabria" },
                    { 716, 25, "Metropolitan City of Rome" },
                    { 717, 25, "Metropolitan City of Turin" },
                    { 718, 25, "Metropolitan City of Venice" },
                    { 719, 25, "Molise" },
                    { 720, 25, "Pesaro and Urbino Province" },
                    { 721, 25, "Piedmont" },
                    { 722, 25, "Province of Alessandria" }
                });

            migrationBuilder.InsertData(
                table: "States",
                columns: new[] { "Id", "CountryId", "Name" },
                values: new object[,]
                {
                    { 723, 25, "Province of Ancona" },
                    { 724, 25, "Province of Ascoli Piceno" },
                    { 725, 25, "Province of Asti" },
                    { 726, 25, "Province of Avellino" },
                    { 727, 25, "Province of Barletta-Andria-Trani" },
                    { 728, 25, "Province of Belluno" },
                    { 729, 25, "Province of Bergamo" },
                    { 730, 25, "Province of Biella" },
                    { 731, 25, "Province of Brescia" },
                    { 732, 25, "Province of Brindisi" },
                    { 733, 25, "Province of Campobasso" },
                    { 734, 25, "Province of Carbonia-Iglesias" },
                    { 735, 25, "Province of Caserta" },
                    { 736, 25, "Province of Catanzaro" },
                    { 737, 25, "Province of Chieti" },
                    { 738, 25, "Province of Como" },
                    { 739, 25, "Province of Cosenza" },
                    { 740, 25, "Province of Cremona" },
                    { 741, 25, "Province of Crotone" },
                    { 742, 25, "Province of Cuneo" },
                    { 743, 25, "Province of Fermo" },
                    { 744, 25, "Province of Ferrara" },
                    { 745, 25, "Province of Ferrara" },
                    { 746, 25, "Province of Forlì-Cesena" },
                    { 747, 25, "Province of Frosinone" },
                    { 748, 25, "Province of Gorizia" },
                    { 749, 25, "Province of Grosseto" },
                    { 750, 25, "Province of Imperia" },
                    { 751, 25, "Province of Isernia" },
                    { 752, 25, "Province of L'Aquila" },
                    { 753, 25, "Province of La Spezia" },
                    { 754, 25, "Province of Latina" },
                    { 755, 25, "Province of Lecce" },
                    { 756, 25, "Province of Lecco" },
                    { 757, 25, "Province of Livorno" },
                    { 758, 25, "Province of Lodi" },
                    { 759, 25, "Province of Lucca" },
                    { 760, 25, "Province of Macerata" },
                    { 761, 25, "Province of Mantua" },
                    { 762, 25, "Province of Massa and Carrara" },
                    { 763, 25, "Province of Matera" },
                    { 764, 25, "Province of Medio Campidano" }
                });

            migrationBuilder.InsertData(
                table: "States",
                columns: new[] { "Id", "CountryId", "Name" },
                values: new object[,]
                {
                    { 765, 25, "Province of Modena" },
                    { 766, 25, "Province of Monza and Brianza" },
                    { 767, 25, "Province of Novara" },
                    { 768, 25, "Province of Nuoro" },
                    { 769, 25, "Province of Ogliastra" },
                    { 770, 25, "Province of Olbia-Tempio" },
                    { 771, 25, "Province of Oristano" },
                    { 772, 25, "Province of Padua" },
                    { 773, 25, "Province of Parma" },
                    { 774, 25, "Province of Pavia" },
                    { 775, 25, "Province of Perugia" },
                    { 776, 25, "Province of Pescara" },
                    { 777, 25, "Province of Piacenza" },
                    { 778, 25, "Province of Pisa" },
                    { 779, 25, "Province of Pistoia" },
                    { 780, 25, "Province of Pordenone" },
                    { 781, 25, "Province of Potenza" },
                    { 782, 25, "Province of Prato" },
                    { 783, 25, "Province of Ravenna" },
                    { 784, 25, "Province of Reggio Emilia" },
                    { 785, 25, "Province of Rieti" },
                    { 786, 25, "Province of Rimini" },
                    { 787, 25, "Province of Rovigo" },
                    { 788, 25, "Province of Salerno" },
                    { 789, 25, "Province of Savona" },
                    { 790, 25, "Province of Siena" },
                    { 791, 25, "Province of Sondrio" },
                    { 792, 25, "Province of Taranto" },
                    { 793, 25, "Province of Teramo" },
                    { 794, 25, "Province of Terni" },
                    { 795, 25, "Province of Treviso" },
                    { 796, 25, "Province of Trieste" },
                    { 797, 25, "Province of Udine" },
                    { 798, 25, "Province of Varese" },
                    { 799, 25, "Province of Verbano-Cusio-Ossola" },
                    { 800, 25, "Province of Vercelli" },
                    { 801, 25, "Province of Verona" },
                    { 802, 25, "Province of Vibo Valentia" },
                    { 803, 25, "Province of Vicenza" },
                    { 804, 25, "Province of Viterbo" },
                    { 805, 25, "Province of Sardinia" },
                    { 806, 25, "Sicily" }
                });

            migrationBuilder.InsertData(
                table: "States",
                columns: new[] { "Id", "CountryId", "Name" },
                values: new object[,]
                {
                    { 807, 25, "South Tyrol" },
                    { 808, 25, "Trentino" },
                    { 809, 25, "Trentino-South Tyrol" },
                    { 810, 25, "Tuscany" },
                    { 811, 25, "Umbria" },
                    { 812, 25, "Veneto" },
                    { 813, 26, "Aichi Prefecture" },
                    { 814, 26, "Akita Prefecture" },
                    { 815, 26, "Aomori Prefecture" },
                    { 816, 26, "Chiba Prefecture" },
                    { 817, 26, "Ehime Prefecture" },
                    { 818, 26, "Fukui Prefecture" },
                    { 819, 26, "Fukuoka Prefecture" },
                    { 820, 26, "Fukushima Prefecture" },
                    { 821, 26, "Gifu Prefecture" },
                    { 822, 26, "Gunma Prefecture" },
                    { 823, 26, "Hiroshima Prefecture" },
                    { 824, 26, "Hokkaidō Prefecture" },
                    { 825, 26, "Hyōgo Prefecture" },
                    { 826, 26, "Ibaraki Prefecture" },
                    { 827, 26, "Ishikawa Prefecture" },
                    { 828, 26, "Iwate Prefecture" },
                    { 829, 26, "Kagawa Prefecture" },
                    { 830, 26, "Kagoshima Prefecture" },
                    { 831, 26, "Kanagawa Prefecture" },
                    { 832, 26, "Kumamoto Prefecture" },
                    { 833, 26, "Kyōto Prefecture Prefecture" },
                    { 834, 26, "Mie Prefecture" },
                    { 835, 26, "Miyagi Prefecture" },
                    { 836, 26, "Miyazaki Prefecture" },
                    { 837, 26, "Nagano Prefecture" },
                    { 838, 26, "Nagasaki Prefecture" },
                    { 839, 26, "Nara Prefecture" },
                    { 840, 26, "Niigata Prefecture" },
                    { 841, 26, "Ōita Prefecture" },
                    { 842, 26, "Okayama Prefecture" },
                    { 843, 26, "Okinawa Prefecture" },
                    { 844, 26, "Ōsaka Prefecture" },
                    { 845, 26, "Saga Prefecture" },
                    { 846, 26, "Saitama Prefecture" },
                    { 847, 26, "Shiga Prefecture" },
                    { 848, 26, "Shimane Prefecture" }
                });

            migrationBuilder.InsertData(
                table: "States",
                columns: new[] { "Id", "CountryId", "Name" },
                values: new object[,]
                {
                    { 849, 26, "Shizuoka Prefecture" },
                    { 850, 26, "Tochigi Prefecture" },
                    { 851, 26, "Tokushima Prefecture" },
                    { 852, 26, "Tokyo" },
                    { 853, 26, "Tottori Prefecture" },
                    { 854, 26, "Toyama Prefecture" },
                    { 855, 26, "Wakayama Prefecture" },
                    { 856, 26, "Yamagata Prefecture" },
                    { 857, 26, "Yamaguchi Prefecture" },
                    { 858, 26, "Yamanashi Prefecture" },
                    { 859, 27, "Johor" },
                    { 860, 27, "Kedah" },
                    { 861, 27, "Kelantan" },
                    { 862, 27, "Kuala Lumpur" },
                    { 863, 27, "Labuan" },
                    { 864, 27, "Melaka" },
                    { 866, 27, "Negeri Sembilan" },
                    { 867, 27, "Pahang" },
                    { 868, 27, "Penang" },
                    { 869, 27, "Perak" },
                    { 870, 27, "Perlis" },
                    { 871, 27, "Putrajaya" },
                    { 872, 27, "Sabah" },
                    { 873, 27, "Sarawak" },
                    { 874, 27, "Selangor" },
                    { 875, 27, "Terengganu" },
                    { 876, 28, "Aguascalientes" },
                    { 877, 28, "Baja California" },
                    { 878, 28, "Baja California Sur" },
                    { 879, 28, "Campeche" },
                    { 880, 28, "Chiapas" },
                    { 881, 28, "Chihuahua" },
                    { 882, 28, "Coahuila" },
                    { 883, 28, "Colima" },
                    { 884, 28, "Durango" },
                    { 885, 28, "Guanajuato" },
                    { 886, 28, "Guerrero" },
                    { 887, 28, "Hidalgo" },
                    { 888, 28, "Jalisco" },
                    { 889, 28, "México" },
                    { 890, 28, "Mexico City" },
                    { 891, 28, "Michoacán" }
                });

            migrationBuilder.InsertData(
                table: "States",
                columns: new[] { "Id", "CountryId", "Name" },
                values: new object[,]
                {
                    { 892, 28, "Morelos" },
                    { 893, 28, "Nayarit" },
                    { 894, 28, "Nuevo León" },
                    { 895, 28, "Oaxaca" },
                    { 896, 28, "Puebla" },
                    { 897, 28, "Querétaro" },
                    { 898, 28, "Quintana Roo" },
                    { 899, 28, "San Luis Potosí" },
                    { 900, 28, "Sinaloa" },
                    { 901, 28, "Sonora" },
                    { 902, 28, "Tabasco" },
                    { 903, 28, "Tamaulipas" },
                    { 904, 28, "Tlaxcala" },
                    { 905, 28, "Veracruz" },
                    { 906, 28, "Yucatán" },
                    { 907, 28, "Zacatecas" },
                    { 908, 29, "Bonaire" },
                    { 909, 29, "Drenthe" },
                    { 910, 29, "Zacatecas" },
                    { 911, 30, "Auckland Region" },
                    { 912, 30, "Bay of Plenty Region" },
                    { 913, 30, "Canterbury Region" },
                    { 914, 30, "Chatham Islands" },
                    { 915, 30, "Gisborne District" },
                    { 916, 30, "Hawke's Bay Region" },
                    { 917, 30, "Manawatu-Wanganui Region" },
                    { 918, 30, "Marlborough Region" },
                    { 919, 30, "Nelson Region" },
                    { 920, 30, "Northland Region" },
                    { 921, 30, "Otago Region" },
                    { 922, 30, "Southland Region" },
                    { 923, 30, "Taranaki Region" },
                    { 924, 30, "Tasman District" },
                    { 925, 30, "Waikato Region" },
                    { 926, 30, "Wellington Region" },
                    { 927, 30, "West Coast Region" },
                    { 928, 31, "Abia State" },
                    { 929, 31, "Adamawa State" },
                    { 930, 31, "Akwa Ibom State" },
                    { 931, 31, "Anambra State" },
                    { 932, 31, "Bauchi State" },
                    { 933, 31, "Bayelsa State" }
                });

            migrationBuilder.InsertData(
                table: "States",
                columns: new[] { "Id", "CountryId", "Name" },
                values: new object[,]
                {
                    { 934, 31, "Benue State" },
                    { 935, 31, "Borno State" },
                    { 936, 31, "Cross River State" },
                    { 937, 31, "Delta State" },
                    { 938, 31, "Ebonyi State" },
                    { 939, 31, "Edo State" },
                    { 940, 31, "Federal Capital Territory" },
                    { 941, 31, "Gombe State" },
                    { 942, 31, "Imo State" },
                    { 943, 31, "Jigawa State" },
                    { 944, 31, "Kaduna State" },
                    { 945, 31, "Kano State" },
                    { 946, 31, "Katsina State" },
                    { 947, 31, "Kebbi State" },
                    { 948, 31, "Kogi State" },
                    { 949, 31, "Kwara State" },
                    { 950, 31, "Lagos" },
                    { 951, 31, "Nasarawa State" },
                    { 952, 31, "Niger State" },
                    { 953, 31, "Ogun State" },
                    { 954, 31, "Ondo State" },
                    { 955, 31, "Osun State" },
                    { 956, 31, "Oyo State" },
                    { 957, 31, "Plateau State" },
                    { 958, 31, "Taraba State" },
                    { 959, 31, "Yobe State" },
                    { 960, 31, "Zamfara State" },
                    { 961, 32, "Akershus" },
                    { 962, 32, "Buskerud" },
                    { 963, 32, "Finnmark" },
                    { 964, 32, "Hedmark" },
                    { 965, 32, "Hordaland" },
                    { 966, 32, "Jan Mayen" },
                    { 967, 32, "Møre og Romsdal" },
                    { 968, 32, "Nord-Trøndelag" },
                    { 969, 32, "Nordland" },
                    { 970, 32, "Oppland" },
                    { 971, 32, "Oslo" },
                    { 972, 32, "Østfold" },
                    { 973, 32, "Rogaland" },
                    { 974, 32, "Sogn og Fjordane" },
                    { 975, 32, "Sør-Trøndelag" }
                });

            migrationBuilder.InsertData(
                table: "States",
                columns: new[] { "Id", "CountryId", "Name" },
                values: new object[,]
                {
                    { 976, 32, "Svalbard" },
                    { 977, 32, "Telemark" },
                    { 978, 32, "Troms" },
                    { 979, 32, "Trøndelag" },
                    { 980, 32, "Vest-Agder" },
                    { 981, 32, "Vestfold" },
                    { 982, 33, "Azad Kashmir" },
                    { 983, 33, "Balochistan" },
                    { 984, 33, "Federally Administered Tribal Areas" },
                    { 985, 33, "Gilgit-Baltistan" },
                    { 986, 33, "Islamabad Capital Territory" },
                    { 987, 33, "Khyber Pakhtunkhwa" },
                    { 988, 33, "Punjab" },
                    { 989, 33, "Sindh" },
                    { 990, 34, "Bocas del Toro Province" },
                    { 991, 34, "Chiriquí Province" },
                    { 992, 34, "Coclé Province" },
                    { 993, 34, "Colón Province" },
                    { 994, 34, "Darién Province" },
                    { 995, 34, "Emberá-Wounaan Comarca" },
                    { 996, 34, "Guna Yala" },
                    { 997, 34, "Herrera Province" },
                    { 998, 34, "Los Santos Province" },
                    { 999, 34, "Ngöbe-Buglé Province" },
                    { 1000, 34, "Panamá Oeste Province" },
                    { 1001, 34, "Panamá Province" },
                    { 1002, 34, "Veraguas Province" },
                    { 1003, 35, "Amazonas" },
                    { 1004, 35, "Áncash" },
                    { 1005, 35, "Apurímac" },
                    { 1006, 35, "Arequipa" },
                    { 1007, 35, "Ayacucho" },
                    { 1008, 35, "Cajamarca" },
                    { 1009, 35, "Callao" },
                    { 1010, 35, "Cusco" },
                    { 1011, 35, "Huancavelica" },
                    { 1012, 35, "Huanuco" },
                    { 1013, 35, "Ica" },
                    { 1014, 35, "Junín" },
                    { 1015, 35, "La Libertad" },
                    { 1016, 35, "Lambayeque" },
                    { 1017, 35, "Lima" }
                });

            migrationBuilder.InsertData(
                table: "States",
                columns: new[] { "Id", "CountryId", "Name" },
                values: new object[,]
                {
                    { 1018, 35, "Madre de Dios" },
                    { 1019, 35, "Moquegua" },
                    { 1020, 35, "Pasco" },
                    { 1021, 35, "Piura" },
                    { 1022, 35, "Piura" },
                    { 1023, 35, "San Martín" },
                    { 1024, 35, "Tacna" },
                    { 1025, 35, "Tumbes" },
                    { 1026, 35, "Ucayali" },
                    { 1027, 36, "Abra" },
                    { 1028, 36, "Agusan del Norte" },
                    { 1029, 36, "Agusan del Sur" },
                    { 1030, 36, "Aklan" },
                    { 1031, 36, "Albay" },
                    { 1032, 36, "Antique" },
                    { 1033, 36, "Apayao" },
                    { 1034, 36, "Aurora" },
                    { 1035, 36, "Autonomous Region in Muslim Mindanao" },
                    { 1036, 36, "Basilan" },
                    { 1037, 36, "Bataan" },
                    { 1038, 36, "Bataan" },
                    { 1039, 36, "Batangas" },
                    { 1040, 36, "Benguet" },
                    { 1041, 36, "Bicol Region" },
                    { 1042, 36, "Biliran" },
                    { 1043, 36, "Bohol" },
                    { 1044, 36, "Bukidnon" },
                    { 1045, 36, "Bulacan" },
                    { 1046, 36, "Cagayan" },
                    { 1047, 36, "Cagayan Valley" },
                    { 1048, 36, "Calabarzon" },
                    { 1049, 36, "Camarines Norte" },
                    { 1050, 36, "Camarines Sur" },
                    { 1051, 36, "Camiguin" },
                    { 1052, 36, "Capiz" },
                    { 1053, 36, "Caraga" },
                    { 1054, 36, "Catanduanes" },
                    { 1055, 36, "Cavite" },
                    { 1056, 36, "Cebu" },
                    { 1057, 36, "Central Luzon" },
                    { 1058, 36, "Central Visayas" },
                    { 1059, 36, "Compostela Valley" }
                });

            migrationBuilder.InsertData(
                table: "States",
                columns: new[] { "Id", "CountryId", "Name" },
                values: new object[,]
                {
                    { 1060, 36, "Cordillera Administrative Region" },
                    { 1061, 36, "Cotabato" },
                    { 1062, 36, "Davao del Norte" },
                    { 1063, 36, "Davao del Sur" },
                    { 1064, 36, "Davao Occidental" },
                    { 1065, 36, "Davao Oriental" },
                    { 1066, 36, "Davao Region" },
                    { 1067, 36, "Dinagat Islands" },
                    { 1068, 36, "Eastern Samar" },
                    { 1069, 36, "Eastern Visayas" },
                    { 1070, 36, "Guimaras" },
                    { 1071, 36, "Ifugao" },
                    { 1072, 36, "Ilocos Norte" },
                    { 1073, 36, "Ilocos Region" },
                    { 1074, 36, "Ilocos Sur" },
                    { 1075, 36, "Iloilo" },
                    { 1076, 36, "Isabela" },
                    { 1077, 36, "Kalinga" },
                    { 1078, 36, "La Union" },
                    { 1079, 36, "Laguna" },
                    { 1080, 36, "Lanao del Norte" },
                    { 1081, 36, "Lanao del Sur" },
                    { 1082, 36, "Leyte" },
                    { 1083, 36, "Maguindanao" },
                    { 1084, 36, "Marinduque" },
                    { 1085, 36, "Masbate" },
                    { 1086, 36, "Metro Manila" },
                    { 1087, 36, "Mimaropa" },
                    { 1088, 36, "Misamis Occidental" },
                    { 1089, 36, "Misamis Oriental" },
                    { 1090, 36, "Mountain Province" },
                    { 1091, 36, "Negros Occidental" },
                    { 1092, 36, "Negros Oriental" },
                    { 1093, 36, "Northern Mindanao" },
                    { 1094, 36, "Northern Samar" },
                    { 1095, 36, "Nueva Ecija" },
                    { 1096, 36, "Nueva Vizcaya" },
                    { 1097, 36, "Occidental Mindoro" },
                    { 1098, 36, "Oriental Mindoro" },
                    { 1099, 36, "Palawan" },
                    { 1100, 36, "Pampanga" },
                    { 1101, 36, "Pangasinan" }
                });

            migrationBuilder.InsertData(
                table: "States",
                columns: new[] { "Id", "CountryId", "Name" },
                values: new object[,]
                {
                    { 1102, 36, "Quezon" },
                    { 1103, 36, "Quirino" },
                    { 1104, 36, "Rizal" },
                    { 1105, 36, "Romblon" },
                    { 1106, 36, "Sarangani" },
                    { 1107, 36, "Siquijor" },
                    { 1108, 36, "Soccsksargen" },
                    { 1109, 36, "Sorsogon" },
                    { 1110, 36, "Sorsogon" },
                    { 1111, 36, "Southern Leyte" },
                    { 1112, 36, "Sultan Kudarat" },
                    { 1113, 36, "Sulu" },
                    { 1114, 36, "Surigao del Norte" },
                    { 1115, 36, "Surigao del Sur" },
                    { 1116, 36, "Tarlac" },
                    { 1117, 36, "Tawi-Tawi" },
                    { 1118, 36, "Western Visayas" },
                    { 1119, 36, "Zambales" },
                    { 1120, 36, "Zamboanga del Norte" },
                    { 1121, 36, "Zamboanga del Sur" },
                    { 1122, 36, "Zamboanga Peninsula" },
                    { 1123, 36, "Zamboanga Sibugay" },
                    { 1124, 37, "Greater Poland Voivodeship" },
                    { 1125, 37, "Kielce" },
                    { 1126, 37, "Kuyavian-Pomeranian Voivodeship" },
                    { 1127, 37, "Lesser Poland Voivodeship" },
                    { 1128, 37, "Lower Silesian Voivodeship" },
                    { 1129, 37, "Lublin Voivodeship" },
                    { 1130, 37, "Lubusz Voivodeship" },
                    { 1131, 37, "Łódź Voivodeship" },
                    { 1132, 37, "Masovian Voivodeship" },
                    { 1133, 37, "Opole Voivodeship" },
                    { 1134, 37, "Podkarpackie Voivodeship" },
                    { 1135, 37, "Podlaskie Voivodeship" },
                    { 1136, 37, "Pomeranian Voivodeship" },
                    { 1137, 37, "Silesian Voivodeship" },
                    { 1138, 37, "Świętokrzyskie Voivodeship" },
                    { 1139, 37, "Warmian-Masurian Voivodeship" },
                    { 1140, 37, "West Pomeranian Voivodeship" },
                    { 1141, 38, "Aveiro District" },
                    { 1142, 38, "Azores" },
                    { 1143, 38, "Beja District" }
                });

            migrationBuilder.InsertData(
                table: "States",
                columns: new[] { "Id", "CountryId", "Name" },
                values: new object[,]
                {
                    { 1144, 38, "Braga District" },
                    { 1145, 38, "Bragança District" },
                    { 1146, 38, "Castelo Branco District" },
                    { 1147, 38, "Coimbra District" },
                    { 1148, 38, "Évora District" },
                    { 1149, 38, "Faro District" },
                    { 1150, 38, "Guarda District" },
                    { 1151, 38, "Leiria District" },
                    { 1152, 38, "Lisbon District" },
                    { 1153, 38, "Madeira" },
                    { 1154, 38, "Portalegre District" },
                    { 1155, 38, "Porto District" },
                    { 1156, 38, "Santarém District" },
                    { 1157, 38, "Setúbal District" },
                    { 1158, 38, "Viana do Castelo District" },
                    { 1159, 38, "Vila Real District" },
                    { 1160, 38, "Viseu District" },
                    { 1161, 39, "Alba" },
                    { 1162, 39, "Arad County" },
                    { 1163, 39, "Arges" },
                    { 1164, 39, "Bacău County" },
                    { 1165, 39, "Bihor County" },
                    { 1166, 39, "Bistrița-Năsăud County" },
                    { 1167, 39, "Botoșani County" },
                    { 1168, 39, "Braila" },
                    { 1169, 39, "Brașov County" },
                    { 1170, 39, "Bucharest" },
                    { 1171, 39, "Buzău County" },
                    { 1172, 39, "Călărași County" },
                    { 1173, 39, "Caraș-Severin County" },
                    { 1174, 39, "Cluj County" },
                    { 1175, 39, "Constanța County" },
                    { 1176, 39, "Covasna County" },
                    { 1177, 39, "Dâmbovița County" },
                    { 1178, 39, "Dolj County" },
                    { 1179, 39, "Galați County" },
                    { 1180, 39, "Giurgiu County" },
                    { 1181, 39, "Gorj County" },
                    { 1182, 39, "Harghita County" },
                    { 1183, 39, "Hunedoara County" },
                    { 1184, 39, "Ialomița County" },
                    { 1185, 39, "Iași County" }
                });

            migrationBuilder.InsertData(
                table: "States",
                columns: new[] { "Id", "CountryId", "Name" },
                values: new object[,]
                {
                    { 1186, 39, "Ilfov County" },
                    { 1187, 39, "Mehedinți County" },
                    { 1188, 39, "Mureș County" },
                    { 1189, 39, "Neamț County" },
                    { 1190, 39, "Olt County" },
                    { 1191, 39, "Prahova County" },
                    { 1192, 39, "Sălaj County" },
                    { 1193, 39, "Satu Mare County" },
                    { 1194, 39, "Sibiu County" },
                    { 1195, 39, "Suceava County" },
                    { 1196, 39, "Teleorman County" },
                    { 1197, 39, "Timiș County" },
                    { 1198, 39, "Tulcea County" },
                    { 1199, 39, "Vâlcea County" },
                    { 1200, 39, "Vaslui County" },
                    { 1201, 39, "Vrancea County" },
                    { 1202, 40, "Altai Krai" },
                    { 1203, 40, "Altai Republic" },
                    { 1204, 40, "Amur Oblast" },
                    { 1205, 40, "Arkhangelsk" },
                    { 1206, 40, "Astrakhan Oblast" },
                    { 1207, 40, "Belgorod Oblast" },
                    { 1208, 40, "Bryansk Oblast" },
                    { 1209, 40, "Chechen Republic" },
                    { 1210, 40, "Chelyabinsk Oblast" },
                    { 1212, 40, "Chukotka Autonomous Oblast" },
                    { 1213, 40, "Chuvash Republic" },
                    { 1214, 40, "Irkutsk" },
                    { 1215, 40, "Ivanovo Oblast" },
                    { 1216, 40, "Jewish Autonomous Oblast" },
                    { 1217, 40, "Kabardino-Balkar Oblast" },
                    { 1218, 40, "Kaliningrad" },
                    { 1219, 40, "Kaluga Oblast" },
                    { 1220, 40, "Kamchatka Krai" },
                    { 1221, 40, "Karachay-Cherkess Republic" },
                    { 1222, 40, "Kemerovo Oblast" },
                    { 1223, 40, "Khabarovsk Krai" },
                    { 1224, 40, "Khanty-Mansi Autonomous Okrug" },
                    { 1225, 40, "Kirov Oblast" },
                    { 1226, 40, "Komi Republic" },
                    { 1227, 40, "Kostroma Oblast" },
                    { 1228, 40, "Krasnodar Krai" }
                });

            migrationBuilder.InsertData(
                table: "States",
                columns: new[] { "Id", "CountryId", "Name" },
                values: new object[,]
                {
                    { 1229, 40, "Krasnoyarsk Krai" },
                    { 1230, 40, "Kurgan Oblast" },
                    { 1231, 40, "Kursk Oblast" },
                    { 1232, 40, "Leningrad Oblast" },
                    { 1233, 40, "Lipetsk Oblast" },
                    { 1234, 40, "Magadan Oblast" },
                    { 1235, 40, "Magadan Oblast" },
                    { 1236, 40, "Mari El Republic" },
                    { 1237, 40, "Moscow" },
                    { 1238, 40, "Moscow Oblast" },
                    { 1239, 40, "Murmansk Oblast" },
                    { 1240, 40, "Nenets Autonomous Okrug" },
                    { 1241, 40, "Nizhny Novgorod Oblast" },
                    { 1242, 40, "Novgorod Oblast" },
                    { 1243, 40, "Novosibirsk" },
                    { 1244, 40, "Omsk Oblast" },
                    { 1245, 40, "Orenburg Oblast" },
                    { 1246, 40, "Oryol Oblast" },
                    { 1247, 40, "Penza Oblast" },
                    { 1248, 40, "Perm Krai" },
                    { 1249, 40, "Primorsky Krai" },
                    { 1250, 40, "Primorsky Krai" },
                    { 1251, 40, "Republic of Adygea" },
                    { 1252, 40, "Republic of Bashkortostan" },
                    { 1253, 40, "Republic of Buryatia" },
                    { 1254, 40, "Republic of Dagestan" },
                    { 1255, 40, "Republic of Ingushetia" },
                    { 1256, 40, "Republic of Kalmykia" },
                    { 1257, 40, "Republic of Karelia" },
                    { 1258, 40, "Republic of Khakassia" },
                    { 1259, 40, "Republic of Mordovia" },
                    { 1260, 40, "Republic of North Ossetia-Alania" },
                    { 1261, 40, "Republic of Tatarstan" },
                    { 1262, 40, "Rostov Oblast" },
                    { 1263, 40, "Ryazan Oblast" },
                    { 1264, 40, "Saint Petersburg" },
                    { 1265, 40, "Sakha Republic" },
                    { 1266, 40, "Sakhalin" },
                    { 1267, 40, "Samara Oblast" },
                    { 1268, 40, "Saratov Oblast" },
                    { 1269, 40, "Sevastopol" },
                    { 1270, 40, "Smolensk Oblast" }
                });

            migrationBuilder.InsertData(
                table: "States",
                columns: new[] { "Id", "CountryId", "Name" },
                values: new object[,]
                {
                    { 1271, 40, "Stavropol Krai" },
                    { 1272, 40, "Sverdlovsk" },
                    { 1273, 40, "Tambov Oblast" },
                    { 1274, 40, "Tomsk Oblast" },
                    { 1275, 40, "Tula Oblast" },
                    { 1276, 40, "Tuva Republic" },
                    { 1277, 40, "Tver Oblast" },
                    { 1278, 40, "Tyumen Oblast" },
                    { 1279, 40, "Udmurt Republic" },
                    { 1280, 40, "Ulyanovsk Oblast" },
                    { 1281, 40, "Vladimir Oblast" },
                    { 1282, 40, "Vologda Oblast" },
                    { 1283, 40, "Voronezh Oblast" },
                    { 1284, 40, "Yamalo-Nenets Autonomous Okrug" },
                    { 1285, 40, "Yaroslavl Oblast" },
                    { 1286, 40, "Zabaykalsky Krai" },
                    { 1287, 41, "Asir Region" },
                    { 1288, 41, "Al Bahah Region" },
                    { 1289, 41, "Al Jawf Region" },
                    { 1290, 41, "Al Madinah Region" },
                    { 1291, 41, "Al-Qassim Region" },
                    { 1292, 41, "Eastern Province" },
                    { 1293, 41, "Ha'il Region" },
                    { 1294, 41, "Jizan Region" },
                    { 1295, 41, "Makkah Region" },
                    { 1296, 41, "Najran Region" },
                    { 1297, 41, "Northern Borders Region" },
                    { 1298, 41, "Riyadh Region" },
                    { 1299, 41, "Tabuk Region" },
                    { 1300, 42, "Central Singapore Community Development Council" },
                    { 1301, 42, "North East Community Development Council" },
                    { 1302, 42, "North West Community Development Council" },
                    { 1303, 42, "South East Community Development Council" },
                    { 1304, 42, "South West Community Development Council" },
                    { 1305, 43, "Eastern Cape" },
                    { 1306, 43, "Free State" },
                    { 1307, 43, "Gauteng" },
                    { 1308, 43, "KwaZulu-Natal" },
                    { 1309, 43, "Limpopo" },
                    { 1310, 43, "Mpumalanga" },
                    { 1311, 43, "North West" },
                    { 1312, 43, "Northern Cape" }
                });

            migrationBuilder.InsertData(
                table: "States",
                columns: new[] { "Id", "CountryId", "Name" },
                values: new object[,]
                {
                    { 1313, 43, "Western Cape" },
                    { 1314, 44, "A Coruña Province" },
                    { 1315, 44, "Albacete Province" },
                    { 1316, 44, "Alicante Province" },
                    { 1317, 44, "Almería Province" },
                    { 1318, 44, "Andalusia" },
                    { 1319, 44, "Araba / Álava" },
                    { 1320, 44, "Aragon" },
                    { 1321, 44, "Badajoz Province" },
                    { 1322, 44, "Balearic Islands" },
                    { 1323, 44, "Barcelona Province" },
                    { 1324, 44, "Basque Country" },
                    { 1325, 44, "Biscay" },
                    { 1326, 44, "Burgos Province" },
                    { 1327, 44, "Cáceres Province" },
                    { 1328, 44, "Cádiz Province" },
                    { 1329, 44, "Canary Islands" },
                    { 1330, 44, "Cantabria" },
                    { 1331, 44, "Castellón Province" },
                    { 1332, 44, "Castile and León" },
                    { 1333, 44, "Castile-La Mancha" },
                    { 1334, 44, "Catalonia" },
                    { 1335, 44, "Ceuta" },
                    { 1336, 44, "Ciudad Real Province" },
                    { 1337, 44, "Community of Madrid" },
                    { 1338, 44, "Córdoba Province" },
                    { 1339, 44, "Cuenca Province" },
                    { 1340, 44, "Extremadura" },
                    { 1341, 44, "Galicia" },
                    { 1342, 44, "Gipuzkoa" },
                    { 1343, 44, "Girona Province" },
                    { 1344, 44, "Granada Province" },
                    { 1345, 44, "Guadalajara Province" },
                    { 1346, 44, "Huelva Province" },
                    { 1347, 44, "Huesca Province" },
                    { 1348, 44, "Jaén Province" },
                    { 1349, 44, "La Rioja" },
                    { 1350, 44, "Las Palmas Province" },
                    { 1351, 44, "León Province" },
                    { 1352, 44, "Lleida Province" },
                    { 1353, 44, "Lugo Province" },
                    { 1354, 44, "Madrid Province" }
                });

            migrationBuilder.InsertData(
                table: "States",
                columns: new[] { "Id", "CountryId", "Name" },
                values: new object[,]
                {
                    { 1355, 44, "Málaga Province" },
                    { 1356, 44, "Melilla" },
                    { 1357, 44, "Murcia Province" },
                    { 1358, 44, "Navarre" },
                    { 1359, 44, "Ourense Province" },
                    { 1360, 44, "Palencia Province" },
                    { 1361, 44, "Pontevedra Province" },
                    { 1362, 44, "Province of Asturias" },
                    { 1363, 44, "Province of Ávila" },
                    { 1364, 44, "Region of Murcia" },
                    { 1365, 44, "Salamanca Province" },
                    { 1366, 44, "Santa Cruz de Tenerife Province" },
                    { 1367, 44, "Segovia Province" },
                    { 1368, 44, "Seville Province" },
                    { 1369, 44, "Soria Province" },
                    { 1370, 44, "Tarragona Province" },
                    { 1371, 44, "Teruel Province" },
                    { 1372, 44, "Toledo Province" },
                    { 1373, 44, "Valencia Province" },
                    { 1374, 44, "Valencian Community" },
                    { 1375, 44, "Valladolid Province" },
                    { 1376, 44, "Zamora Province" },
                    { 1377, 45, "Busan" },
                    { 1378, 45, "Chungcheongbuk-do" },
                    { 1379, 45, "Chungcheongnam-do" },
                    { 1380, 45, "Daegu" },
                    { 1381, 45, "Daejeon" },
                    { 1382, 45, "Gangwon-do" },
                    { 1383, 45, "Gwangju" },
                    { 1384, 45, "Gyeonggi-do" },
                    { 1385, 45, "Gyeongsangbuk-do" },
                    { 1386, 45, "Gyeongsangnam-do" },
                    { 1387, 45, "Incheon" },
                    { 1388, 45, "Jeju-do" },
                    { 1389, 45, "Jeollabuk-do" },
                    { 1390, 45, "Jeollanam-do" },
                    { 1391, 45, "Seoul" },
                    { 1392, 45, "Ulsan" },
                    { 1393, 46, "Blekinge" },
                    { 1394, 46, "Dalarna County" },
                    { 1395, 46, "Gävleborg County" },
                    { 1396, 46, "Gotland County" }
                });

            migrationBuilder.InsertData(
                table: "States",
                columns: new[] { "Id", "CountryId", "Name" },
                values: new object[,]
                {
                    { 1397, 46, "Halland County" },
                    { 1398, 46, "Jönköping County" },
                    { 1399, 46, "Kalmar County" },
                    { 1400, 46, "Kronoberg County" },
                    { 1401, 46, "Norrbotten County" },
                    { 1402, 46, "Örebro County" },
                    { 1403, 46, "Östergötland County" },
                    { 1404, 46, "Skåne County" },
                    { 1405, 46, "Södermanland County" },
                    { 1406, 46, "Stockholm County" },
                    { 1407, 46, "Uppsala County" },
                    { 1408, 46, "Värmland County" },
                    { 1409, 46, "Västerbotten County" },
                    { 1410, 46, "Västernorrland County" },
                    { 1411, 46, "Västmanland County" },
                    { 1412, 46, "Västra Götaland County" },
                    { 1413, 47, "Aargau" },
                    { 1414, 47, "Appenzell Ausserrhoden" },
                    { 1415, 47, "Appenzell Innerrhoden" },
                    { 1416, 47, "Basel-Landschaft" },
                    { 1417, 47, "canton of Bern" },
                    { 1418, 47, "Canton of Fribourg" },
                    { 1419, 47, "Canton of Geneva" },
                    { 1420, 47, "Canton of Jura" },
                    { 1421, 47, "Canton of Lucerne" },
                    { 1422, 47, "Canton of Neuchâtel" },
                    { 1423, 47, "Canton of Schaffhausen" },
                    { 1424, 47, "Canton of Solothurn" },
                    { 1425, 47, "Canton of St. Gallen" },
                    { 1426, 47, "Canton of Valais" },
                    { 1427, 47, "Canton of Vaud" },
                    { 1428, 47, "Canton of Zug" },
                    { 1429, 47, "canton of Zürich" },
                    { 1430, 47, "Glarus" },
                    { 1431, 47, "Graubünden" },
                    { 1432, 47, "Nidwalden" },
                    { 1433, 47, "Obwalden" },
                    { 1434, 47, "Schwyz" },
                    { 1435, 47, "Thurgau" },
                    { 1436, 47, "Ticino" },
                    { 1437, 47, "Uri" },
                    { 1438, 48, "Amnat Charoen" }
                });

            migrationBuilder.InsertData(
                table: "States",
                columns: new[] { "Id", "CountryId", "Name" },
                values: new object[,]
                {
                    { 1439, 48, "Ang Thong" },
                    { 1440, 48, "Bangkok" },
                    { 1441, 48, "Bueng Kan" },
                    { 1442, 48, "Buri Ram" },
                    { 1443, 48, "Chachoengsao" },
                    { 1444, 48, "Chai Nat" },
                    { 1445, 48, "Chanthaburi" },
                    { 1446, 48, "Chiang Mai" },
                    { 1447, 48, "Chiang Rai" },
                    { 1448, 48, "Chon Buri" },
                    { 1449, 48, "Chumphon" },
                    { 1450, 48, "Kalasin" },
                    { 1451, 48, "Kamphaeng Phet" },
                    { 1452, 48, "Kanchanaburi" },
                    { 1453, 48, "Khon Kaen" },
                    { 1454, 48, "Krabi" },
                    { 1455, 48, "Lampang" },
                    { 1456, 48, "Lamphun" },
                    { 1457, 48, "Loei" },
                    { 1458, 48, "Lopburi" },
                    { 1459, 48, "Mae Hong Son" },
                    { 1460, 48, "Maha Sarakham" },
                    { 1461, 48, "Mukdahan" },
                    { 1462, 48, "Nakhon Nayok" },
                    { 1463, 48, "Nakhon Pathom" },
                    { 1464, 48, "Nakhon Phanom" },
                    { 1465, 48, "Nakhon Sawan" },
                    { 1466, 48, "Nakhon Si Thammarat" },
                    { 1467, 48, "Nan" },
                    { 1468, 48, "Narathiwat" },
                    { 1469, 48, "Nong Bua Lam Phu" },
                    { 1470, 48, "Nong Khai" },
                    { 1471, 48, "Nonthaburi" },
                    { 1472, 42, "Pathum Thani" },
                    { 1473, 48, "Pattani" },
                    { 1474, 48, "Pattaya" },
                    { 1475, 48, "Phang Nga" },
                    { 1476, 48, "Phatthalung" },
                    { 1477, 48, "Phayao" },
                    { 1478, 48, "Phetchabun" },
                    { 1479, 48, "Phetchaburi" },
                    { 1480, 48, "Phichit" }
                });

            migrationBuilder.InsertData(
                table: "States",
                columns: new[] { "Id", "CountryId", "Name" },
                values: new object[,]
                {
                    { 1481, 48, "Phitsanulok" },
                    { 1482, 48, "Phra Nakhon Si Ayutthaya" },
                    { 1483, 48, "Phrae" },
                    { 1484, 48, "Phuket" },
                    { 1485, 48, "Prachin Buri" },
                    { 1486, 48, "Prachuap Khiri Khan" },
                    { 1487, 48, "Ranong" },
                    { 1488, 48, "Ratchaburi" },
                    { 1489, 48, "Rayong" },
                    { 1490, 48, "Roi Et" },
                    { 1491, 48, "Sa Kaeo" },
                    { 1492, 48, "Sakon Nakhon" },
                    { 1493, 48, "Samut Prakan" },
                    { 1494, 48, "Samut Sakhon" },
                    { 1495, 48, "Samut Songkhram" },
                    { 1496, 48, "Saraburi" },
                    { 1497, 48, "Satun" },
                    { 1498, 48, "Si Sa Ket" },
                    { 1499, 48, "Sing Buri" },
                    { 1500, 48, "Songkhla" },
                    { 1501, 48, "Sukhothai" },
                    { 1502, 48, "Suphanburi" },
                    { 1503, 48, "Surat Thani" },
                    { 1504, 48, "Surin" },
                    { 1505, 48, "Tak" },
                    { 1506, 48, "Trang" },
                    { 1507, 48, "Trat" },
                    { 1508, 48, "Ubon Ratchathani" },
                    { 1509, 48, "Udon Thani" },
                    { 1510, 48, "Uthai Thani" },
                    { 1511, 48, "Uttaradit" },
                    { 1512, 48, "Yala" },
                    { 1513, 48, "Yasothon" },
                    { 1514, 49, "Adana Province" },
                    { 1515, 49, "Adıyaman Province" },
                    { 1516, 49, "Afyonkarahisar Province" },
                    { 1517, 49, "Ağrı Province" },
                    { 1518, 49, "Aksaray Province" },
                    { 1519, 49, "Amasya Province" },
                    { 1520, 49, "Ankara Province" },
                    { 1521, 49, "Antalya Province" },
                    { 1522, 49, "Ardahan Province" }
                });

            migrationBuilder.InsertData(
                table: "States",
                columns: new[] { "Id", "CountryId", "Name" },
                values: new object[,]
                {
                    { 1523, 49, "Artvin Province" },
                    { 1524, 49, "Aydın Province" },
                    { 1525, 49, "Balıkesir Province" },
                    { 1526, 49, "Bartın Province" },
                    { 1527, 49, "Batman Province" },
                    { 1528, 49, "Bayburt Province" },
                    { 1529, 49, "Bilecik Province" },
                    { 1530, 49, "Bingöl Province" },
                    { 1531, 49, "Bitlis Province" },
                    { 1532, 49, "Bolu Province" },
                    { 1533, 49, "Burdur Province" },
                    { 1534, 49, "Bursa Province" },
                    { 1535, 49, "Çanakkale Province" },
                    { 1536, 49, "Çankırı Province" },
                    { 1537, 49, "Çorum Province" },
                    { 1538, 49, "Denizli Province" },
                    { 1539, 49, "Diyarbakır Province" },
                    { 1540, 49, "Düzce Province" },
                    { 1541, 49, "Edirne Province" },
                    { 1542, 49, "Elazığ Province" },
                    { 1543, 49, "Erzincan Province" },
                    { 1544, 49, "Erzurum Province" },
                    { 1545, 50, "Abu Dhabi" },
                    { 1546, 50, "Ajman" },
                    { 1547, 50, "Dubai" },
                    { 1548, 50, "Fujairah" },
                    { 1549, 50, "Ras al-Khaimah" },
                    { 1550, 50, "Sharjah" },
                    { 1551, 50, "Umm al-Quwain" },
                    { 1552, 51, "London, City of" },
                    { 1553, 51, "Aberdeen City" },
                    { 1554, 51, "Aberdeenshire" },
                    { 1555, 51, "Angus" },
                    { 1556, 51, "Argyll and Bute" },
                    { 1557, 51, "Clackmannanshire" },
                    { 1558, 51, "Dumfries and Galloway" },
                    { 1559, 51, "Dundee City" },
                    { 1560, 51, "East Ayrshire" },
                    { 1561, 51, "East Dunbartonshire" },
                    { 1562, 51, "East Lothian" },
                    { 1563, 51, "East Renfrewshire" },
                    { 1564, 51, "Edinburgh, City of" }
                });

            migrationBuilder.InsertData(
                table: "States",
                columns: new[] { "Id", "CountryId", "Name" },
                values: new object[,]
                {
                    { 1565, 51, "Eilean Siar" },
                    { 1566, 51, "Falkirk" },
                    { 1567, 51, "Fife" },
                    { 1568, 51, "Glasgow City" },
                    { 1569, 51, "Highland" },
                    { 1570, 51, "Inverclyde" },
                    { 1571, 51, "Midlothian" },
                    { 1572, 51, "Moray" },
                    { 1573, 51, "North Ayrshire" },
                    { 1574, 51, "North Lanarkshire" },
                    { 1575, 51, "Orkney Islands" },
                    { 1576, 51, "Perth and Kinross" },
                    { 1577, 51, "Renfrewshire" },
                    { 1578, 51, "Scottish Borders" },
                    { 1579, 51, "Shetland Islands" },
                    { 1580, 51, "South Ayrshire" },
                    { 1581, 51, "South Lanarkshire" },
                    { 1582, 51, "Stirling" },
                    { 1583, 51, "West Dunbartonshire" },
                    { 1584, 51, "West Lothian" },
                    { 1585, 51, "Antrim and Newtownabbey" },
                    { 1586, 51, "Ards and North Down" },
                    { 1587, 51, "Armagh City, Banbridge and Craigavon" },
                    { 1588, 51, "Belfast City" },
                    { 1589, 51, "Causeway Coast and Glens" },
                    { 1590, 51, "Derry and Strabane" },
                    { 1591, 51, "Fermanagh and Omagh" },
                    { 1592, 51, "Lisburn and Castlereagh" },
                    { 1593, 51, "Mid and East Antrim" },
                    { 1594, 51, "Mid-Ulster" },
                    { 1595, 51, "Newry, Mourne and Down" },
                    { 1596, 51, "Barking and Dagenham" },
                    { 1597, 51, "Barnet" },
                    { 1598, 51, "Bexley" },
                    { 1599, 51, "Brent" },
                    { 1600, 51, "Bromley" },
                    { 1601, 51, "Camden" },
                    { 1602, 51, "Croydon" },
                    { 1603, 51, "Ealing" },
                    { 1604, 51, "Enfield" },
                    { 1605, 51, "Greenwich" },
                    { 1606, 51, "Hackney" }
                });

            migrationBuilder.InsertData(
                table: "States",
                columns: new[] { "Id", "CountryId", "Name" },
                values: new object[,]
                {
                    { 1607, 51, "Hammersmith and Fulham" },
                    { 1608, 51, "Haringey" },
                    { 1609, 51, "Harrow" },
                    { 1610, 51, "Havering" },
                    { 1611, 51, "Hillingdon" },
                    { 1612, 51, "Hounslow" },
                    { 1613, 51, "Islington" },
                    { 1614, 51, "Kensington and Chelsea" },
                    { 1615, 51, "Kingston upon Thames" },
                    { 1616, 51, "Lambeth" },
                    { 1617, 51, "Lewisham" },
                    { 1618, 51, "Merton" },
                    { 1619, 51, "Newham" },
                    { 1620, 51, "Redbridge" },
                    { 1621, 51, "Richmond upon Thames" },
                    { 1622, 51, "Southwark" },
                    { 1623, 51, "Sutton" },
                    { 1624, 51, "Tower Hamlets" },
                    { 1625, 51, "Waltham Forest" },
                    { 1626, 51, "Wandsworth" },
                    { 1627, 51, "Westminster" },
                    { 1628, 51, "Barnsley" },
                    { 1629, 51, "Birmingham" },
                    { 1630, 51, "Bolton" },
                    { 1631, 51, "Bradford" },
                    { 1632, 51, "Bury" },
                    { 1633, 51, "Calderdale" },
                    { 1634, 51, "Coventry" },
                    { 1635, 51, "Doncaster" },
                    { 1636, 51, "Dudley" },
                    { 1637, 51, "Gateshead" },
                    { 1638, 51, "Kirklees" },
                    { 1639, 51, "Knowsley" },
                    { 1640, 51, "Leeds" },
                    { 1641, 51, "Liverpool" },
                    { 1642, 51, "Manchester" },
                    { 1643, 51, "Newcastle upon Tyne" },
                    { 1644, 51, "North Tyneside" },
                    { 1645, 51, "Oldham" },
                    { 1646, 51, "Rochdale" },
                    { 1647, 51, "Rotherham" },
                    { 1648, 51, "Salford" }
                });

            migrationBuilder.InsertData(
                table: "States",
                columns: new[] { "Id", "CountryId", "Name" },
                values: new object[,]
                {
                    { 1649, 51, "Sandwell" },
                    { 1650, 51, "Sefton" },
                    { 1651, 51, "Salford" },
                    { 1652, 51, "Sheffield" },
                    { 1653, 51, "Solihull" },
                    { 1654, 51, "South Tyneside" },
                    { 1655, 51, "St. Helens" },
                    { 1656, 51, "Stockport" },
                    { 1657, 51, "Sunderland" },
                    { 1658, 51, "Tameside" },
                    { 1659, 51, "Trafford" },
                    { 1660, 51, "Wakefield" },
                    { 1661, 51, "Walsall" },
                    { 1662, 51, "Wigan" },
                    { 1663, 51, "Wirral" },
                    { 1664, 51, "Wolverhampton" },
                    { 1665, 51, "Buckinghamshire" },
                    { 1666, 51, "Cambridgeshire" },
                    { 1667, 51, "Cumbria" },
                    { 1668, 51, "Derbyshire" },
                    { 1669, 51, "Devon" },
                    { 1670, 51, "Dorset" },
                    { 1671, 51, "East Sussex" },
                    { 1672, 51, "Essex" },
                    { 1673, 51, "Gloucestershire" },
                    { 1674, 51, "Hampshire" },
                    { 1675, 51, "Hertfordshire" },
                    { 1676, 51, "Kent" },
                    { 1677, 51, "Lancashire" },
                    { 1678, 51, "Leicestershire" },
                    { 1679, 51, "Lincolnshire" },
                    { 1680, 51, "Norfolk" },
                    { 1681, 51, "North Yorkshire" },
                    { 1682, 51, "Northamptonshire" },
                    { 1683, 51, "Nottinghamshire" },
                    { 1684, 51, "Oxfordshire" },
                    { 1685, 51, "Somerset" },
                    { 1686, 51, "Staffordshire" },
                    { 1687, 51, "Suffolk" },
                    { 1688, 51, "Surrey" },
                    { 1689, 51, "Warwickshire" },
                    { 1690, 51, "West Sussex" }
                });

            migrationBuilder.InsertData(
                table: "States",
                columns: new[] { "Id", "CountryId", "Name" },
                values: new object[,]
                {
                    { 1691, 51, "Worcestershire" },
                    { 1692, 51, "Bath and North East Somerset" },
                    { 1693, 51, "Bedford" },
                    { 1694, 51, "Blackburn with Darwen" },
                    { 1695, 51, "Blackpool" },
                    { 1696, 51, "Blaenau Gwent" },
                    { 1697, 51, "Bournemouth, Christchurch and Poole" },
                    { 1698, 51, "Bracknell Forest" },
                    { 1699, 51, "Bridgend [Pen-y-bont ar Ogwr GB-POG]" },
                    { 1700, 51, "Brighton and Hove" },
                    { 1701, 51, "Bristol, City of" },
                    { 1702, 51, "Caerphilly [Caerffili GB-CAF]" },
                    { 1703, 51, "Cardiff [Caerdydd GB-CRD]" },
                    { 1704, 51, "Carmarthenshire [Sir Gaerfyrddin GB-GFY]" },
                    { 1705, 51, "Central Bedfordshire" },
                    { 1706, 51, "Ceredigion [Sir Ceredigion]" },
                    { 1707, 51, "Cheshire East" },
                    { 1708, 51, "Cheshire West and Chester" },
                    { 1709, 51, "Conwy" },
                    { 1710, 51, "Cornwall" },
                    { 1711, 51, "Darlington" },
                    { 1712, 51, "Denbighshire [Sir Ddinbych GB-DDB]" },
                    { 1713, 51, "Derby" },
                    { 1714, 51, "Durham, County" },
                    { 1715, 51, "East Riding of Yorkshire" },
                    { 1716, 51, "Flintshire [Sir y Fflint GB-FFL]" },
                    { 1717, 51, "Gwynedd" },
                    { 1718, 51, "Halton" },
                    { 1719, 51, "Hartlepool" },
                    { 1720, 51, "Herefordshire" },
                    { 1721, 51, "Isle of Anglesey [Sir Ynys Môn GB-YNM]" },
                    { 1722, 51, "Isle of Wight" },
                    { 1723, 51, "Isles of Scilly" },
                    { 1724, 51, "Kingston upon Hull" },
                    { 1725, 51, "Leicester" },
                    { 1726, 51, "Luton" },
                    { 1727, 51, "Medway" },
                    { 1728, 51, "Merthyr Tydfil [Merthyr Tudful GB-MTU]" },
                    { 1729, 51, "Middlesbrough" },
                    { 1730, 51, "Milton Keynes" },
                    { 1731, 51, "Monmouthshire [Sir Fynwy GB-FYN]" },
                    { 1732, 51, "Neath Port Talbot [Castell-nedd Port Talbot GB-CTL]" }
                });

            migrationBuilder.InsertData(
                table: "States",
                columns: new[] { "Id", "CountryId", "Name" },
                values: new object[,]
                {
                    { 1733, 51, "Newport [Casnewydd GB-CNW]" },
                    { 1734, 51, "North East Lincolnshire" },
                    { 1735, 51, "North Lincolnshire" },
                    { 1736, 51, "North Somerset" },
                    { 1737, 51, "Northumberland" },
                    { 1738, 51, "Nottingham" },
                    { 1739, 51, "Pembrokeshire [Sir Benfro GB-BNF]" },
                    { 1740, 51, "Peterborough" },
                    { 1741, 51, "Plymouth" },
                    { 1742, 51, "Portsmouth" },
                    { 1743, 51, "Powys" },
                    { 1744, 51, "Reading" },
                    { 1745, 51, "Redcar and Cleveland" },
                    { 1746, 51, "Rhondda Cynon Taff [Rhondda CynonTaf]" },
                    { 1747, 51, "Rutland" },
                    { 1748, 51, "Shropshire" },
                    { 1749, 51, "Slough" },
                    { 1750, 51, "South Gloucestershire" },
                    { 1751, 51, "Southampton" },
                    { 1752, 51, "Southend-on-Sea" },
                    { 1753, 51, "Stockton-on-Tees" },
                    { 1754, 51, "Stoke-on-Trent" },
                    { 1755, 51, "Swansea [Abertawe GB-ATA]" },
                    { 1756, 51, "Swindon" },
                    { 1757, 51, "Telford and Wrekin" },
                    { 1758, 51, "Thurrock" },
                    { 1759, 51, "Torbay" },
                    { 1760, 51, "Torfaen [Tor-faen]" },
                    { 1761, 51, "Vale of Glamorgan, The [Bro Morgannwg GB-BMG]" },
                    { 1762, 51, "Warrington" },
                    { 1763, 51, "West Berkshire" },
                    { 1764, 51, "Wiltshire" },
                    { 1765, 51, "Windsor and Maidenhead" },
                    { 1766, 51, "Wokingham" },
                    { 1767, 51, "Wrexham [Wrecsam GB-WRC]" },
                    { 1768, 51, "York" },
                    { 1769, 51, "Umm al-Quwain" },
                    { 1770, 52, "An Giang" },
                    { 1771, 52, "Bà Rịa-Vũng Tàu" },
                    { 1772, 52, "Bắc Giang" },
                    { 1773, 52, "Bắc Kạn" },
                    { 1774, 52, "Bạc Liêu" }
                });

            migrationBuilder.InsertData(
                table: "States",
                columns: new[] { "Id", "CountryId", "Name" },
                values: new object[,]
                {
                    { 1775, 52, "Bắc Ninh" },
                    { 1776, 52, "Bến Tre" },
                    { 1777, 52, "Bình Dương" },
                    { 1778, 52, "Bình Định" },
                    { 1779, 52, "Bình Phước" },
                    { 1780, 52, "Bình Thuận" },
                    { 1781, 52, "Cà Mau" },
                    { 1782, 52, "Cao Bằng" },
                    { 1783, 52, "Da Nang" },
                    { 1784, 52, "Đắk Lắk" },
                    { 1785, 52, "Đắk Lắk" },
                    { 1786, 52, "Điện Biên" },
                    { 1787, 52, "Đồng Nai" },
                    { 1788, 52, "Đồng Tháp" },
                    { 1789, 52, "Gia Lai" },
                    { 1790, 52, "Hà Giang" },
                    { 1791, 52, "Hà Nam" },
                    { 1792, 52, "Hà Tây" },
                    { 1793, 52, "Hà Tĩnh" },
                    { 1794, 52, "Hải Dương" },
                    { 1795, 52, "Haiphong" },
                    { 1796, 52, "Hanoi" },
                    { 1797, 52, "Hậu Giang" },
                    { 1798, 52, "Ho Chi Minh City" },
                    { 1799, 52, "Hòa Bình" },
                    { 1800, 52, "Hưng Yên" },
                    { 1801, 52, "Khánh Hòa" },
                    { 1802, 52, "Kiên Giang" },
                    { 1803, 52, "Kon Tum" },
                    { 1804, 52, "Lai Châu" },
                    { 1805, 52, "Lâm Đồng" },
                    { 1806, 52, "Lạng Sơn" },
                    { 1807, 52, "Lào Cai" },
                    { 1808, 52, "Long An" },
                    { 1809, 52, "Nam Định" },
                    { 1810, 52, "Nghệ An" },
                    { 1811, 52, "Ninh Bình" },
                    { 1812, 52, "Ninh Thuận" },
                    { 1813, 52, "Phú Thọ" },
                    { 1814, 52, "Phú Yên" },
                    { 1815, 52, "Quảng Bình" },
                    { 1816, 52, "Quảng Nam" }
                });

            migrationBuilder.InsertData(
                table: "States",
                columns: new[] { "Id", "CountryId", "Name" },
                values: new object[,]
                {
                    { 1817, 52, "Quảng Ngãi" },
                    { 1818, 52, "Quảng Ninh" },
                    { 1819, 52, "Quảng Trị" },
                    { 1820, 52, "Sóc Trăng" },
                    { 1821, 52, "Sơn La" },
                    { 1822, 52, "Tây Ninh" },
                    { 1823, 52, "Thái Bình" },
                    { 1824, 52, "Thái Nguyên" },
                    { 1825, 52, "Thanh Hóa" },
                    { 1826, 52, "Thừa Thiên-Huế" },
                    { 1827, 52, "Tiền Giang" },
                    { 1828, 52, "Trà Vinh" },
                    { 1829, 52, "Tuyên Quang" },
                    { 1830, 52, "Vĩnh Long" },
                    { 1831, 52, "Vĩnh Phúc" },
                    { 1832, 52, "Yên Bái" },
                    { 1833, 48, "Nakhon Ratchasima" }
                });

            
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 51);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 52);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 53);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 54);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 55);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 56);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 57);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 58);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 59);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 60);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 61);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 62);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 63);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 64);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 65);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 66);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 67);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 68);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 69);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 70);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 71);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 72);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 73);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 74);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 75);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 76);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 77);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 78);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 79);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 80);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 81);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 82);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 83);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 84);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 85);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 86);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 87);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 88);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 89);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 90);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 91);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 92);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 93);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 94);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 95);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 96);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 97);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 98);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 99);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 100);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 101);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 102);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 103);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 104);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 105);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 106);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 107);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 108);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 109);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 110);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 111);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 112);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 113);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 114);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 115);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 116);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 117);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 118);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 119);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 120);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 121);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 122);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 123);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 124);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 125);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 126);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 127);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 128);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 129);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 130);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 131);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 132);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 133);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 134);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 135);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 136);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 137);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 138);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 139);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 140);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 141);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 142);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 143);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 144);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 145);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 146);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 147);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 148);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 149);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 150);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 151);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 152);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 153);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 154);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 155);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 156);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 157);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 158);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 159);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 160);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 161);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 162);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 163);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 164);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 165);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 166);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 167);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 168);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 169);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 170);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 171);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 172);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 173);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 174);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 175);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 176);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 177);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 178);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 179);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 180);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 181);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 182);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 183);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 184);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 185);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 186);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 187);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 188);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 189);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 190);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 191);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 192);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 193);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 194);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 195);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 196);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 197);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 198);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 199);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 200);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 201);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 202);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 203);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 204);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 205);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 206);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 207);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 208);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 209);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 210);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 211);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 212);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 213);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 214);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 215);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 216);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 217);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 218);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 219);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 220);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 221);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 222);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 223);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 224);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 225);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 226);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 227);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 228);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 229);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 230);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 231);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 232);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 233);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 234);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 235);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 236);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 237);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 238);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 239);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 240);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 241);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 242);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 243);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 244);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 245);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 246);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 247);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 248);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 249);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 250);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 251);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 252);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 253);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 254);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 255);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 256);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 257);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 258);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 259);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 260);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 261);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 262);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 263);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 264);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 265);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 266);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 267);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 268);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 269);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 270);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 271);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 272);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 273);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 274);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 275);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 276);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 277);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 278);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 279);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 280);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 281);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 282);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 283);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 284);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 285);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 286);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 287);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 288);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 289);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 290);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 291);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 292);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 293);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 294);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 295);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 296);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 297);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 298);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 299);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 300);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 301);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 302);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 303);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 304);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 305);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 306);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 307);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 308);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 309);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 310);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 311);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 312);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 313);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 314);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 315);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 316);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 317);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 318);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 319);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 320);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 321);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 322);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 323);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 324);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 325);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 326);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 327);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 328);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 329);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 330);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 331);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 332);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 333);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 334);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 335);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 336);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 337);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 338);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 339);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 340);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 341);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 342);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 343);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 344);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 345);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 346);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 347);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 348);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 349);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 350);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 351);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 352);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 353);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 354);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 355);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 356);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 357);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 358);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 359);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 360);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 361);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 362);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 363);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 364);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 365);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 366);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 367);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 368);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 369);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 370);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 371);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 372);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 373);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 374);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 375);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 376);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 377);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 378);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 379);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 380);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 381);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 382);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 383);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 384);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 385);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 386);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 387);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 388);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 389);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 390);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 391);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 392);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 393);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 394);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 395);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 396);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 397);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 398);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 399);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 400);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 401);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 402);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 403);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 404);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 405);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 406);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 407);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 408);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 409);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 410);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 411);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 412);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 413);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 414);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 415);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 416);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 417);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 418);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 419);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 420);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 421);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 422);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 423);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 424);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 425);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 426);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 427);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 428);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 429);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 430);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 431);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 432);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 433);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 434);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 435);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 436);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 437);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 438);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 439);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 440);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 441);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 442);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 443);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 444);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 445);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 446);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 447);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 448);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 449);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 450);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 451);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 452);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 453);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 454);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 455);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 456);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 457);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 458);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 459);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 460);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 461);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 462);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 463);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 464);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 465);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 466);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 467);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 468);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 469);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 470);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 471);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 472);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 473);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 474);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 475);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 476);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 477);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 478);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 479);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 480);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 481);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 482);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 483);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 484);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 485);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 486);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 487);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 488);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 489);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 490);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 491);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 492);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 493);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 494);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 495);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 496);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 497);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 498);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 499);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 500);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 501);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 502);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 503);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 504);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 505);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 506);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 507);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 508);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 509);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 510);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 511);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 512);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 513);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 514);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 515);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 516);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 517);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 518);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 519);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 520);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 521);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 522);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 523);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 524);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 525);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 526);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 527);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 528);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 529);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 530);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 531);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 532);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 533);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 534);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 535);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 536);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 537);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 538);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 539);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 540);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 541);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 542);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 543);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 544);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 545);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 546);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 547);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 548);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 549);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 550);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 551);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 552);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 553);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 554);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 555);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 556);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 557);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 558);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 559);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 560);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 561);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 562);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 563);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 564);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 565);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 566);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 567);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 568);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 569);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 570);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 571);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 572);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 573);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 574);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 575);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 576);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 577);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 578);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 579);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 580);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 581);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 582);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 583);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 584);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 585);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 586);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 587);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 588);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 589);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 590);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 591);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 592);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 593);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 594);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 595);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 596);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 597);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 598);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 599);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 600);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 601);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 602);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 603);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 604);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 605);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 606);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 607);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 608);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 609);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 610);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 611);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 612);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 613);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 614);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 615);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 616);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 617);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 618);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 619);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 620);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 621);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 622);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 623);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 624);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 625);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 626);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 627);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 628);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 629);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 630);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 631);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 632);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 633);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 634);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 635);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 636);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 637);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 638);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 639);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 640);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 641);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 642);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 643);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 644);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 645);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 646);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 647);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 648);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 649);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 650);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 651);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 652);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 653);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 654);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 655);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 656);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 657);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 658);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 659);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 660);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 661);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 662);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 663);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 664);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 665);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 666);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 667);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 668);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 669);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 670);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 671);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 672);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 673);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 674);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 675);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 676);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 677);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 678);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 679);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 680);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 681);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 682);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 683);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 684);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 685);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 686);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 687);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 688);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 689);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 690);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 691);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 692);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 693);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 694);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 695);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 696);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 697);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 698);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 699);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 700);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 701);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 702);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 703);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 704);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 705);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 706);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 707);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 708);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 709);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 710);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 711);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 712);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 713);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 714);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 715);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 716);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 717);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 718);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 719);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 720);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 721);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 722);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 723);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 724);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 725);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 726);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 727);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 728);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 729);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 730);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 731);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 732);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 733);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 734);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 735);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 736);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 737);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 738);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 739);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 740);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 741);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 742);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 743);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 744);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 745);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 746);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 747);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 748);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 749);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 750);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 751);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 752);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 753);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 754);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 755);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 756);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 757);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 758);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 759);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 760);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 761);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 762);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 763);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 764);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 765);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 766);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 767);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 768);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 769);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 770);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 771);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 772);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 773);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 774);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 775);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 776);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 777);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 778);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 779);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 780);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 781);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 782);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 783);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 784);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 785);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 786);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 787);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 788);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 789);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 790);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 791);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 792);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 793);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 794);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 795);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 796);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 797);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 798);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 799);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 800);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 801);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 802);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 803);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 804);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 805);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 806);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 807);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 808);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 809);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 810);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 811);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 812);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 813);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 814);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 815);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 816);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 817);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 818);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 819);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 820);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 821);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 822);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 823);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 824);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 825);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 826);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 827);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 828);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 829);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 830);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 831);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 832);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 833);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 834);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 835);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 836);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 837);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 838);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 839);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 840);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 841);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 842);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 843);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 844);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 845);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 846);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 847);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 848);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 849);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 850);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 851);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 852);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 853);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 854);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 855);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 856);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 857);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 858);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 859);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 860);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 861);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 862);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 863);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 864);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 866);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 867);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 868);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 869);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 870);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 871);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 872);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 873);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 874);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 875);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 876);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 877);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 878);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 879);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 880);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 881);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 882);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 883);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 884);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 885);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 886);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 887);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 888);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 889);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 890);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 891);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 892);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 893);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 894);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 895);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 896);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 897);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 898);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 899);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 900);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 901);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 902);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 903);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 904);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 905);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 906);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 907);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 908);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 909);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 910);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 911);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 912);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 913);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 914);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 915);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 916);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 917);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 918);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 919);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 920);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 921);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 922);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 923);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 924);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 925);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 926);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 927);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 928);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 929);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 930);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 931);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 932);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 933);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 934);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 935);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 936);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 937);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 938);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 939);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 940);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 941);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 942);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 943);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 944);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 945);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 946);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 947);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 948);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 949);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 950);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 951);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 952);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 953);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 954);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 955);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 956);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 957);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 958);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 959);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 960);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 961);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 962);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 963);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 964);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 965);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 966);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 967);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 968);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 969);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 970);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 971);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 972);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 973);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 974);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 975);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 976);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 977);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 978);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 979);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 980);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 981);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 982);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 983);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 984);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 985);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 986);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 987);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 988);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 989);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 990);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 991);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 992);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 993);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 994);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 995);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 996);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 997);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 998);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 999);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1000);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1001);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1002);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1003);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1004);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1005);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1006);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1007);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1008);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1009);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1010);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1011);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1012);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1013);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1014);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1015);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1016);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1017);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1018);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1019);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1020);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1021);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1022);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1023);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1024);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1025);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1026);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1027);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1028);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1029);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1030);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1031);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1032);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1033);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1034);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1035);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1036);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1037);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1038);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1039);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1040);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1041);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1042);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1043);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1044);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1045);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1046);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1047);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1048);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1049);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1050);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1051);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1052);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1053);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1054);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1055);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1056);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1057);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1058);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1059);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1060);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1061);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1062);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1063);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1064);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1065);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1066);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1067);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1068);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1069);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1070);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1071);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1072);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1073);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1074);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1075);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1076);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1077);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1078);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1079);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1080);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1081);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1082);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1083);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1084);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1085);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1086);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1087);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1088);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1089);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1090);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1091);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1092);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1093);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1094);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1095);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1096);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1097);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1098);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1099);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1100);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1101);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1102);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1103);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1104);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1105);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1106);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1107);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1108);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1109);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1110);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1111);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1112);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1113);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1114);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1115);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1116);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1117);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1118);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1119);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1120);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1121);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1122);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1123);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1124);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1125);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1126);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1127);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1128);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1129);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1130);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1131);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1132);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1133);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1134);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1135);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1136);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1137);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1138);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1139);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1140);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1141);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1142);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1143);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1144);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1145);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1146);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1147);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1148);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1149);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1150);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1151);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1152);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1153);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1154);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1155);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1156);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1157);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1158);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1159);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1160);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1161);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1162);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1163);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1164);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1165);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1166);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1167);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1168);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1169);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1170);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1171);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1172);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1173);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1174);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1175);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1176);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1177);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1178);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1179);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1180);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1181);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1182);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1183);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1184);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1185);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1186);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1187);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1188);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1189);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1190);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1191);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1192);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1193);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1194);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1195);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1196);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1197);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1198);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1199);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1200);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1201);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1202);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1203);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1204);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1205);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1206);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1207);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1208);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1209);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1210);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1212);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1213);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1214);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1215);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1216);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1217);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1218);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1219);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1220);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1221);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1222);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1223);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1224);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1225);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1226);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1227);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1228);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1229);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1230);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1231);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1232);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1233);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1234);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1235);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1236);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1237);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1238);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1239);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1240);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1241);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1242);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1243);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1244);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1245);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1246);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1247);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1248);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1249);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1250);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1251);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1252);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1253);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1254);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1255);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1256);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1257);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1258);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1259);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1260);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1261);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1262);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1263);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1264);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1265);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1266);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1267);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1268);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1269);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1270);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1271);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1272);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1273);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1274);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1275);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1276);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1277);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1278);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1279);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1280);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1281);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1282);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1283);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1284);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1285);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1286);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1287);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1288);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1289);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1290);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1291);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1292);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1293);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1294);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1295);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1296);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1297);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1298);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1299);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1300);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1301);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1302);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1303);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1304);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1305);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1306);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1307);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1308);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1309);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1310);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1311);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1312);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1313);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1314);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1315);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1316);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1317);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1318);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1319);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1320);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1321);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1322);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1323);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1324);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1325);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1326);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1327);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1328);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1329);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1330);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1331);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1332);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1333);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1334);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1335);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1336);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1337);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1338);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1339);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1340);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1341);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1342);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1343);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1344);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1345);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1346);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1347);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1348);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1349);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1350);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1351);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1352);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1353);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1354);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1355);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1356);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1357);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1358);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1359);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1360);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1361);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1362);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1363);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1364);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1365);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1366);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1367);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1368);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1369);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1370);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1371);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1372);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1373);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1374);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1375);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1376);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1377);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1378);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1379);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1380);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1381);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1382);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1383);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1384);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1385);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1386);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1387);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1388);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1389);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1390);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1391);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1392);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1393);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1394);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1395);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1396);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1397);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1398);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1399);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1400);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1401);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1402);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1403);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1404);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1405);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1406);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1407);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1408);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1409);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1410);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1411);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1412);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1413);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1414);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1415);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1416);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1417);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1418);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1419);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1420);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1421);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1422);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1423);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1424);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1425);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1426);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1427);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1428);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1429);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1430);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1431);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1432);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1433);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1434);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1435);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1436);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1437);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1438);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1439);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1440);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1441);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1442);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1443);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1444);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1445);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1446);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1447);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1448);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1449);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1450);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1451);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1452);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1453);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1454);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1455);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1456);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1457);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1458);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1459);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1460);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1461);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1462);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1463);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1464);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1465);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1466);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1467);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1468);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1469);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1470);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1471);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1472);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1473);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1474);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1475);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1476);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1477);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1478);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1479);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1480);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1481);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1482);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1483);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1484);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1485);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1486);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1487);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1488);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1489);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1490);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1491);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1492);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1493);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1494);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1495);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1496);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1497);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1498);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1499);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1500);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1501);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1502);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1503);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1504);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1505);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1506);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1507);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1508);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1509);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1510);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1511);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1512);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1513);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1514);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1515);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1516);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1517);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1518);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1519);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1520);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1521);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1522);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1523);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1524);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1525);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1526);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1527);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1528);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1529);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1530);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1531);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1532);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1533);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1534);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1535);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1536);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1537);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1538);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1539);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1540);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1541);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1542);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1543);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1544);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1545);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1546);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1547);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1548);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1549);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1550);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1551);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1552);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1553);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1554);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1555);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1556);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1557);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1558);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1559);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1560);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1561);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1562);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1563);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1564);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1565);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1566);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1567);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1568);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1569);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1570);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1571);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1572);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1573);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1574);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1575);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1576);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1577);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1578);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1579);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1580);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1581);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1582);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1583);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1584);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1585);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1586);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1587);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1588);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1589);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1590);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1591);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1592);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1593);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1594);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1595);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1596);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1597);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1598);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1599);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1600);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1601);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1602);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1603);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1604);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1605);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1606);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1607);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1608);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1609);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1610);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1611);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1612);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1613);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1614);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1615);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1616);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1617);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1618);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1619);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1620);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1621);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1622);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1623);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1624);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1625);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1626);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1627);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1628);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1629);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1630);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1631);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1632);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1633);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1634);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1635);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1636);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1637);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1638);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1639);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1640);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1641);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1642);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1643);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1644);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1645);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1646);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1647);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1648);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1649);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1650);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1651);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1652);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1653);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1654);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1655);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1656);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1657);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1658);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1659);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1660);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1661);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1662);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1663);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1664);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1665);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1666);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1667);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1668);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1669);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1670);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1671);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1672);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1673);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1674);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1675);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1676);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1677);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1678);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1679);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1680);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1681);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1682);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1683);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1684);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1685);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1686);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1687);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1688);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1689);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1690);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1691);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1692);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1693);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1694);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1695);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1696);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1697);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1698);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1699);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1700);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1701);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1702);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1703);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1704);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1705);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1706);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1707);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1708);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1709);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1710);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1711);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1712);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1713);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1714);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1715);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1716);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1717);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1718);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1719);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1720);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1721);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1722);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1723);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1724);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1725);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1726);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1727);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1728);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1729);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1730);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1731);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1732);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1733);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1734);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1735);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1736);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1737);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1738);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1739);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1740);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1741);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1742);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1743);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1744);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1745);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1746);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1747);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1748);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1749);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1750);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1751);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1752);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1753);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1754);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1755);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1756);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1757);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1758);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1759);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1760);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1761);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1762);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1763);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1764);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1765);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1766);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1767);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1768);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1769);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1770);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1771);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1772);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1773);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1774);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1775);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1776);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1777);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1778);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1779);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1780);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1781);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1782);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1783);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1784);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1785);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1786);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1787);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1788);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1789);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1790);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1791);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1792);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1793);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1794);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1795);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1796);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1797);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1798);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1799);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1800);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1801);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1802);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1803);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1804);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1805);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1806);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1807);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1808);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1809);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1810);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1811);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1812);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1813);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1814);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1815);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1816);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1817);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1818);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1819);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1820);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1821);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1822);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1823);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1824);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1825);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1826);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1827);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1828);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1829);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1830);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1831);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1832);

            migrationBuilder.DeleteData(
                table: "States",
                keyColumn: "Id",
                keyValue: 1833);

            migrationBuilder.DeleteData(
                table: "Country",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Country",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Country",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Country",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Country",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Country",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Country",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Country",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Country",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Country",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Country",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Country",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Country",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Country",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Country",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Country",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Country",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Country",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "Country",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "Country",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "Country",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "Country",
                keyColumn: "Id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "Country",
                keyColumn: "Id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "Country",
                keyColumn: "Id",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "Country",
                keyColumn: "Id",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "Country",
                keyColumn: "Id",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "Country",
                keyColumn: "Id",
                keyValue: 28);

            migrationBuilder.DeleteData(
                table: "Country",
                keyColumn: "Id",
                keyValue: 29);

            migrationBuilder.DeleteData(
                table: "Country",
                keyColumn: "Id",
                keyValue: 30);

            migrationBuilder.DeleteData(
                table: "Country",
                keyColumn: "Id",
                keyValue: 31);

            migrationBuilder.DeleteData(
                table: "Country",
                keyColumn: "Id",
                keyValue: 32);

            migrationBuilder.DeleteData(
                table: "Country",
                keyColumn: "Id",
                keyValue: 33);

            migrationBuilder.DeleteData(
                table: "Country",
                keyColumn: "Id",
                keyValue: 34);

            migrationBuilder.DeleteData(
                table: "Country",
                keyColumn: "Id",
                keyValue: 35);

            migrationBuilder.DeleteData(
                table: "Country",
                keyColumn: "Id",
                keyValue: 36);

            migrationBuilder.DeleteData(
                table: "Country",
                keyColumn: "Id",
                keyValue: 37);

            migrationBuilder.DeleteData(
                table: "Country",
                keyColumn: "Id",
                keyValue: 38);

            migrationBuilder.DeleteData(
                table: "Country",
                keyColumn: "Id",
                keyValue: 39);

            migrationBuilder.DeleteData(
                table: "Country",
                keyColumn: "Id",
                keyValue: 40);

            migrationBuilder.DeleteData(
                table: "Country",
                keyColumn: "Id",
                keyValue: 41);

            migrationBuilder.DeleteData(
                table: "Country",
                keyColumn: "Id",
                keyValue: 42);

            migrationBuilder.DeleteData(
                table: "Country",
                keyColumn: "Id",
                keyValue: 43);

            migrationBuilder.DeleteData(
                table: "Country",
                keyColumn: "Id",
                keyValue: 44);

            migrationBuilder.DeleteData(
                table: "Country",
                keyColumn: "Id",
                keyValue: 45);

            migrationBuilder.DeleteData(
                table: "Country",
                keyColumn: "Id",
                keyValue: 46);

            migrationBuilder.DeleteData(
                table: "Country",
                keyColumn: "Id",
                keyValue: 47);

            migrationBuilder.DeleteData(
                table: "Country",
                keyColumn: "Id",
                keyValue: 48);

            migrationBuilder.DeleteData(
                table: "Country",
                keyColumn: "Id",
                keyValue: 49);

            migrationBuilder.DeleteData(
                table: "Country",
                keyColumn: "Id",
                keyValue: 50);

            migrationBuilder.DeleteData(
                table: "Country",
                keyColumn: "Id",
                keyValue: 51);

            migrationBuilder.DeleteData(
                table: "Country",
                keyColumn: "Id",
                keyValue: 52);
        }
    }
}
