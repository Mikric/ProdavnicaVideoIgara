using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class PromenjeniSeedPodaci : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Izdavaci",
                keyColumn: "Id",
                keyValue: 1,
                column: "Drzava",
                value: "Poland");

            migrationBuilder.UpdateData(
                table: "Izdavaci",
                keyColumn: "Id",
                keyValue: 3,
                column: "Drzava",
                value: "USA");

            migrationBuilder.InsertData(
                table: "Izdavaci",
                columns: new[] { "Id", "Drzava", "Naziv" },
                values: new object[,]
                {
                    { 4, "USA", "Rockstar Games" },
                    { 5, "USA", "Bethesda Softworks" },
                    { 6, "USA", "Electronic Arts" },
                    { 7, "France", "Ubisoft" },
                    { 8, "USA", "Sony Interactive Entertainment" },
                    { 9, "Japan", "Capcom" },
                    { 10, "Japan", "Square Enix" },
                    { 11, "USA", "Xbox Game Studios" },
                    { 12, "USA", "2K" },
                    { 13, "USA", "Activision" },
                    { 14, "USA", "Blizzard Entertainment" },
                    { 15, "Japan", "Bandai Namco Entertainment" },
                    { 16, "Japan", "Sega" },
                    { 17, "Japan", "Konami" },
                    { 18, "USA", "Devolver Digital" },
                    { 19, "USA", "Annapurna Interactive" },
                    { 20, "United Kingdom", "Team17" },
                    { 21, "Sweden", "Paradox Interactive" },
                    { 22, "USA", "ConcernedApe" },
                    { 23, "Australia", "Team Cherry" },
                    { 24, "USA", "Supergiant Games" },
                    { 25, "Belgium", "Larian Studios" },
                    { 26, "Sweden", "Mojang Studios" },
                    { 27, "USA", "Re-Logic" },
                    { 28, "Poland", "11 bit studios" }
                });

            migrationBuilder.UpdateData(
                table: "VideoIgre",
                keyColumn: "Id",
                keyValue: 1,
                column: "Opis",
                value: "A monster hunter for hire crosses a war-torn open world in search of a missing girl he raised as his daughter.");

            migrationBuilder.UpdateData(
                table: "VideoIgre",
                keyColumn: "Id",
                keyValue: 2,
                column: "Opis",
                value: "A mercenary with cybernetic implants chases immortality in a neon megacity ruled by corporations and gangs.");

            migrationBuilder.UpdateData(
                table: "VideoIgre",
                keyColumn: "Id",
                keyValue: 3,
                column: "Opis",
                value: "A hero wakes after a hundred years, explores a ruined kingdom and sets out to save the princess from an ancient evil.");

            migrationBuilder.UpdateData(
                table: "VideoIgre",
                keyColumn: "Id",
                keyValue: 4,
                column: "Opis",
                value: "A cheerful plumber travels between colorful kingdoms and takes control of enemies by throwing his magical hat.");

            migrationBuilder.UpdateData(
                table: "VideoIgre",
                keyColumn: "Id",
                keyValue: 5,
                column: "Opis",
                value: "A test subject escapes an underground laboratory by solving spatial riddles with a gun that links two distant surfaces.");

            migrationBuilder.UpdateData(
                table: "VideoIgre",
                keyColumn: "Id",
                keyValue: 6,
                column: "Opis",
                value: "A silent physicist joins the resistance against an alien empire that has occupied the Earth.");

            migrationBuilder.InsertData(
                table: "VideoIgre",
                columns: new[] { "Id", "Cena", "Embedding", "GodinaIzdavanja", "IzdavacId", "Naziv", "Opis" },
                values: new object[,]
                {
                    { 79, 59.99m, null, 2020, 2, "Animal Crossing: New Horizons", "Settle on a peaceful island, decorate your home, catch fish and chat with friendly animal neighbors at your own pace." },
                    { 80, 59.99m, null, 2017, 2, "Mario Kart 8 Deluxe", "Famous cartoon characters speed around wild tracks and throw shells and bananas at each other, fun for the whole family." }
                });

            migrationBuilder.UpdateData(
                table: "Zanrovi",
                keyColumn: "Id",
                keyValue: 2,
                column: "Naziv",
                value: "Action");

            migrationBuilder.UpdateData(
                table: "Zanrovi",
                keyColumn: "Id",
                keyValue: 3,
                column: "Naziv",
                value: "Adventure");

            migrationBuilder.UpdateData(
                table: "Zanrovi",
                keyColumn: "Id",
                keyValue: 6,
                column: "Naziv",
                value: "Shooter");

            migrationBuilder.InsertData(
                table: "Zanrovi",
                columns: new[] { "Id", "Naziv" },
                values: new object[,]
                {
                    { 7, "Strategy" },
                    { 8, "Simulation" },
                    { 9, "Sports" },
                    { 10, "Racing" },
                    { 11, "Horror" },
                    { 12, "Fighting" },
                    { 13, "Survival" },
                    { 14, "Stealth" },
                    { 15, "Roguelike" },
                    { 16, "Sandbox" }
                });

            migrationBuilder.InsertData(
                table: "VideoIgraZanrovi",
                columns: new[] { "VideoIgraId", "ZanrId", "Primarni" },
                values: new object[,]
                {
                    { 79, 8, true },
                    { 79, 16, false },
                    { 80, 10, true }
                });

            migrationBuilder.InsertData(
                table: "VideoIgre",
                columns: new[] { "Id", "Cena", "Embedding", "GodinaIzdavanja", "IzdavacId", "Naziv", "Opis" },
                values: new object[,]
                {
                    { 7, 59.99m, null, 2022, 15, "Elden Ring", "An exiled warrior roams a vast shattered land, defeats demigods in punishing battles and seeks to become its new lord." },
                    { 8, 59.99m, null, 2016, 15, "Dark Souls III", "A cursed undead fights brutal bosses in a dying gothic realm where every mistake is punished and the fire is fading." },
                    { 9, 29.99m, null, 2013, 4, "Grand Theft Auto V", "Three criminals plan daring bank heists and cause chaos across a sunny satirical city." },
                    { 10, 59.99m, null, 2018, 4, "Red Dead Redemption 2", "An aging outlaw rides with his gang through the last days of the Wild West while the law closes in." },
                    { 11, 39.99m, null, 2011, 5, "The Elder Scrolls V: Skyrim", "A prisoner in a snowy northern province learns to absorb dragon souls and shout with the power of an ancient language." },
                    { 12, 19.99m, null, 2015, 5, "Fallout 4", "A parent leaves an underground vault two centuries after a nuclear war to search for a kidnapped son in the wasteland." },
                    { 13, 39.99m, null, 2020, 5, "Doom Eternal", "A furious lone marine tears through armies of demons from hell with shotguns and a chainsaw to heavy metal music." },
                    { 14, 29.99m, null, 2016, 5, "Dishonored 2", "A dethroned empress sneaks through a plague-ridden coastal city and uses supernatural powers to take back her crown." },
                    { 15, 19.99m, null, 2010, 6, "Mass Effect 2", "A starship commander recruits a team of specialists for a suicide mission against aliens who abduct human colonies." },
                    { 16, 19.99m, null, 2008, 6, "Dead Space", "An engineer is trapped on a silent mining spaceship where the crew has turned into mutated corpses." },
                    { 17, 0.99m, null, 2014, 6, "The Sims 4", "Create people, build their homes and guide their careers, friendships and love lives day after day." },
                    { 18, 69.99m, null, 2023, 6, "EA Sports FC 24", "Lead real football clubs and stars through leagues and cups in licensed stadiums." },
                    { 19, 14.99m, null, 2005, 6, "Need for Speed: Most Wanted", "An illegal street driver climbs a blacklist of rivals while escaping aggressive police chases." },
                    { 20, 39.99m, null, 2021, 6, "It Takes Two", "A divorcing couple is turned into tiny dolls and must cooperate to repair their relationship, made only for two players." },
                    { 21, 19.99m, null, 2009, 7, "Assassin's Creed II", "A young nobleman in Renaissance Italy avenges his murdered family by joining a secret order of hooded killers." },
                    { 22, 19.99m, null, 2012, 7, "Far Cry 3", "A tourist stranded on a tropical island hunts pirates to free his captured friends and slowly loses his sanity." },
                    { 23, 29.99m, null, 2013, 7, "Rayman Legends", "A limbless hero and his funny friends run and jump through hand-painted worlds, some of them in rhythm with songs." },
                    { 24, 19.99m, null, 2015, 7, "Rainbow Six Siege", "Two small teams of counter-terrorist operators attack and defend buildings with gadgets, planning and destructible walls." },
                    { 25, 49.99m, null, 2018, 8, "God of War", "A former Greek god and his young son carry the ashes of the boy's mother through the realms of Norse mythology." },
                    { 26, 39.99m, null, 2013, 8, "The Last of Us", "A hardened smuggler escorts a teenage girl across a country destroyed by a fungal infection that turns people into monsters." },
                    { 27, 49.99m, null, 2017, 8, "Horizon Zero Dawn", "A tribal archer hunts animal-like machines in a distant future where nature has reclaimed the old cities." },
                    { 28, 69.99m, null, 2022, 8, "Gran Turismo 7", "Collect, tune and drive hundreds of authentic cars on famous circuits with realistic physics." },
                    { 29, 39.99m, null, 2018, 8, "Marvel's Spider-Man", "A superhero swings between the skyscrapers of New York and balances crime fighting with his private life." },
                    { 30, 59.99m, null, 2020, 8, "Ghost of Tsushima", "A lone samurai abandons his code of honor to defend his island from the Mongol invasion." },
                    { 31, 19.99m, null, 2005, 9, "Resident Evil 4", "A government agent enters a remote European village full of hostile infected locals to rescue the president's daughter." },
                    { 32, 59.99m, null, 2023, 9, "Street Fighter 6", "Martial artists from around the world meet in one-on-one duels with combos, special moves and online tournaments." },
                    { 33, 29.99m, null, 2018, 9, "Monster Hunter: World", "Track enormous beasts through living ecosystems, slay them with friends and craft better armor from their remains." },
                    { 34, 29.99m, null, 2019, 9, "Devil May Cry 5", "Stylish demon slayers juggle enemies with swords, pistols and a mechanical arm in spectacular combat." },
                    { 35, 69.99m, null, 2020, 10, "Final Fantasy VII Remake", "A former soldier with a giant sword joins eco-terrorists who fight a company draining the life of the planet." },
                    { 36, 19.99m, null, 2015, 10, "Life Is Strange", "A shy photography student discovers she can rewind time and changes the fate of her best friend and their small town." },
                    { 37, 14.99m, null, 2013, 10, "Tomb Raider", "A young archaeologist is shipwrecked on a mysterious island and learns to survive against a violent cult." },
                    { 38, 9.99m, null, 2001, 11, "Halo: Combat Evolved", "An armored super soldier crash-lands on a giant ring in space and uncovers its terrible purpose." },
                    { 39, 59.99m, null, 2021, 11, "Forza Horizon 5", "Join a festival of fast cars and drive freely across the deserts, jungles and towns of Mexico." },
                    { 40, 19.99m, null, 2019, 11, "Age of Empires II: Definitive Edition", "Gather resources, build a medieval town and command knights and archers against rival civilizations in real time." },
                    { 41, 59.99m, null, 2020, 11, "Microsoft Flight Simulator", "Pilot detailed airplanes over the whole planet with live weather and real airports." },
                    { 42, 39.99m, null, 2018, 11, "Sea of Thieves", "Sail a ship with friends, dig up buried treasure and battle other pirate crews on a shared ocean." },
                    { 43, 29.99m, null, 2020, 11, "Ori and the Will of the Wisps", "A small glowing spirit leaps through a beautiful wounded forest to find a lost owl in an emotional tale." },
                    { 44, 19.99m, null, 2007, 12, "BioShock", "A plane crash survivor explores a decaying underwater city where a utopian experiment and genetic mutation went wrong." },
                    { 45, 59.99m, null, 2016, 12, "Civilization VI", "Guide a nation from the stone age to the space age, turn by turn, through science, culture, diplomacy and war." },
                    { 46, 59.99m, null, 2023, 12, "NBA 2K24", "Dribble, dunk and shoot with professional basketball players or build your own career on the court." },
                    { 47, 49.99m, null, 2016, 12, "XCOM 2", "Command a guerrilla squad in tense turn-based battles against alien rulers, where fallen soldiers never come back." },
                    { 48, 19.99m, null, 2007, 13, "Call of Duty 4: Modern Warfare", "Elite British and American soldiers race to stop ultranationalists from launching nuclear missiles." },
                    { 49, 39.99m, null, 2020, 13, "Tony Hawk's Pro Skater 1 + 2", "Chain flips, grinds and jumps on a skateboard through schools, warehouses and parks to a punk rock soundtrack." },
                    { 50, 59.99m, null, 2019, 13, "Sekiro: Shadows Die Twice", "A one-armed shinobi seeks revenge and protects his young master through precise sword duels in feudal Japan." },
                    { 51, 19.99m, null, 2016, 14, "Overwatch", "Two teams of colorful heroes with unique abilities clash over objectives in a bright near-future world." },
                    { 52, 14.99m, null, 2010, 14, "StarCraft II: Wings of Liberty", "Humans, insect-like swarms and an advanced psychic race fight for control of the galaxy in fast base-building warfare." },
                    { 53, 19.99m, null, 2012, 14, "Diablo III", "Slay hordes of demons in dark dungeons and collect ever more powerful loot." },
                    { 54, 14.99m, null, 2004, 14, "World of Warcraft", "Thousands of players share a persistent fantasy world, form guilds and raid dungeons together online." },
                    { 55, 69.99m, null, 2024, 15, "Tekken 8", "A bitter feud between father and son is settled with fists and kicks in a brutal three-dimensional tournament." },
                    { 56, 19.99m, null, 2017, 16, "Sonic Mania", "A blue hedgehog dashes at supersonic speed through loops and springs in a tribute to the sixteen-bit era." },
                    { 57, 54.99m, null, 2023, 16, "Football Manager 2024", "Take the role of a soccer coach who picks tactics, signs transfers and handles the press, without kicking the ball yourself." },
                    { 58, 59.99m, null, 2022, 16, "Total War: Warhammer III", "Lead huge fantasy armies of ogres, demons and dwarfs through empire management and massive battles." },
                    { 59, 19.99m, null, 2015, 17, "Metal Gear Solid V: The Phantom Pain", "A legendary mercenary wakes from a coma, builds a private army and infiltrates enemy bases unseen." },
                    { 60, 19.99m, null, 2001, 17, "Silent Hill 2", "A grieving widower receives a letter from his dead wife and looks for her in a foggy town that reflects his guilt." },
                    { 61, 9.99m, null, 2012, 18, "Hotline Miami", "A masked killer clears buildings of Russian mobsters in split-second violence with a pulsing eighties soundtrack." },
                    { 62, 24.99m, null, 2022, 18, "Cult of the Lamb", "A cute possessed animal starts a religious community in the woods, cares for the followers and preaches to them." },
                    { 63, 39.99m, null, 2014, 18, "The Talos Principle", "A robot solves logic challenges among ancient ruins and questions what it means to be conscious." },
                    { 64, 29.99m, null, 2022, 19, "Stray", "A lost cat wanders the alleys of a walled neon city inhabited only by robots and looks for a way back outside." },
                    { 65, 24.99m, null, 2019, 19, "Outer Wilds", "An astronaut explores a tiny solar system caught in a time loop that ends with the sun exploding every 22 minutes." },
                    { 66, 14.99m, null, 2012, 8, "Journey", "A robed traveler crosses endless sand toward a distant mountain and meets silent strangers along the way." },
                    { 67, 24.99m, null, 2018, 20, "Overcooked! 2", "Friends chop, cook and serve meals together in chaotic kitchens before the time runs out." },
                    { 68, 29.99m, null, 2016, 20, "Worms W.M.D", "Squads of tiny cartoon creatures take turns blowing each other up with ridiculous weapons on destructible landscapes." },
                    { 69, 49.99m, null, 2020, 21, "Crusader Kings III", "Rule a medieval dynasty through marriages, plots, betrayal and inheritance across many generations." },
                    { 70, 29.99m, null, 2015, 21, "Cities: Skylines", "Design a modern city with roads, public transport, water and power, and keep the citizens happy." },
                    { 71, 14.99m, null, 2016, 22, "Stardew Valley", "Leave an office job, restore your grandfather's old farm, grow crops and befriend the villagers." },
                    { 72, 14.99m, null, 2017, 23, "Hollow Knight", "A tiny masked insect explores a vast ruined underground kingdom full of secrets and difficult enemies." },
                    { 73, 24.99m, null, 2020, 24, "Hades", "The son of the god of the dead fights his way out of the underworld, dies and tries again with new divine gifts." },
                    { 74, 59.99m, null, 2023, 25, "Baldur's Gate 3", "A party of adventurers infected with mind-controlling parasites makes choices and rolls dice in a rich fantasy story." },
                    { 75, 26.99m, null, 2011, 26, "Minecraft", "Mine blocks, craft tools and build anything you can imagine in an endless world made of cubes." },
                    { 76, 9.99m, null, 2011, 27, "Terraria", "Dig deep, collect ores, build houses and fight giant bosses in a two-dimensional pixel world." },
                    { 77, 29.99m, null, 2018, 28, "Frostpunk", "Lead the last city on a frozen Earth, keep the generator burning and decide which laws are worth the lives they save." },
                    { 78, 19.99m, null, 2014, 28, "This War of Mine", "Ordinary civilians hide in a besieged city and search for food and medicine at night, facing painful moral choices." }
                });

            migrationBuilder.InsertData(
                table: "VideoIgraZanrovi",
                columns: new[] { "VideoIgraId", "ZanrId", "Primarni" },
                values: new object[,]
                {
                    { 7, 1, true },
                    { 7, 2, false },
                    { 8, 1, true },
                    { 8, 2, false },
                    { 9, 2, true },
                    { 9, 3, false },
                    { 10, 2, true },
                    { 10, 3, false },
                    { 11, 1, true },
                    { 11, 3, false },
                    { 12, 1, true },
                    { 12, 6, false },
                    { 13, 2, false },
                    { 13, 6, true },
                    { 14, 2, false },
                    { 14, 14, true },
                    { 15, 1, true },
                    { 15, 6, false },
                    { 16, 6, false },
                    { 16, 11, true },
                    { 16, 13, false },
                    { 17, 8, true },
                    { 17, 16, false },
                    { 18, 8, false },
                    { 18, 9, true },
                    { 19, 2, false },
                    { 19, 10, true },
                    { 20, 3, true },
                    { 20, 4, false },
                    { 20, 5, false },
                    { 21, 2, true },
                    { 21, 3, false },
                    { 21, 14, false },
                    { 22, 3, false },
                    { 22, 6, true },
                    { 23, 4, true },
                    { 24, 6, true },
                    { 24, 7, false },
                    { 25, 2, true },
                    { 25, 3, false },
                    { 26, 3, true },
                    { 26, 11, false },
                    { 26, 13, false },
                    { 27, 1, true },
                    { 27, 2, false },
                    { 28, 8, false },
                    { 28, 10, true },
                    { 29, 2, true },
                    { 29, 3, false },
                    { 30, 2, true },
                    { 30, 14, false },
                    { 31, 6, false },
                    { 31, 11, true },
                    { 32, 12, true },
                    { 33, 1, true },
                    { 33, 2, false },
                    { 34, 2, true },
                    { 35, 1, true },
                    { 35, 2, false },
                    { 36, 3, true },
                    { 37, 2, false },
                    { 37, 3, true },
                    { 37, 13, false },
                    { 38, 2, false },
                    { 38, 6, true },
                    { 39, 10, true },
                    { 40, 7, true },
                    { 41, 8, true },
                    { 42, 2, false },
                    { 42, 3, true },
                    { 43, 3, false },
                    { 43, 4, true },
                    { 44, 6, true },
                    { 44, 11, false },
                    { 45, 7, true },
                    { 46, 8, false },
                    { 46, 9, true },
                    { 47, 7, true },
                    { 48, 6, true },
                    { 49, 9, true },
                    { 50, 2, true },
                    { 50, 14, false },
                    { 51, 6, true },
                    { 52, 7, true },
                    { 53, 1, true },
                    { 53, 2, false },
                    { 54, 1, true },
                    { 54, 3, false },
                    { 55, 12, true },
                    { 56, 4, true },
                    { 57, 7, false },
                    { 57, 8, false },
                    { 57, 9, true },
                    { 58, 7, true },
                    { 59, 2, false },
                    { 59, 14, true },
                    { 60, 3, false },
                    { 60, 11, true },
                    { 61, 2, true },
                    { 62, 2, false },
                    { 62, 8, false },
                    { 62, 15, true },
                    { 63, 5, true },
                    { 64, 3, true },
                    { 64, 5, false },
                    { 65, 3, true },
                    { 65, 5, false },
                    { 66, 3, true },
                    { 67, 8, true },
                    { 68, 2, false },
                    { 68, 7, true },
                    { 69, 1, false },
                    { 69, 7, true },
                    { 70, 7, false },
                    { 70, 8, true },
                    { 71, 1, false },
                    { 71, 8, true },
                    { 72, 2, false },
                    { 72, 3, false },
                    { 72, 4, true },
                    { 73, 2, false },
                    { 73, 15, true },
                    { 74, 1, true },
                    { 74, 3, false },
                    { 74, 7, false },
                    { 75, 13, false },
                    { 75, 16, true },
                    { 76, 3, false },
                    { 76, 16, true },
                    { 77, 7, true },
                    { 77, 8, false },
                    { 77, 13, false },
                    { 78, 7, false },
                    { 78, 13, true }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "VideoIgraZanrovi",
                keyColumns: new[] { "VideoIgraId", "ZanrId" },
                keyValues: new object[] { 7, 1 });

            migrationBuilder.DeleteData(
                table: "VideoIgraZanrovi",
                keyColumns: new[] { "VideoIgraId", "ZanrId" },
                keyValues: new object[] { 7, 2 });

            migrationBuilder.DeleteData(
                table: "VideoIgraZanrovi",
                keyColumns: new[] { "VideoIgraId", "ZanrId" },
                keyValues: new object[] { 8, 1 });

            migrationBuilder.DeleteData(
                table: "VideoIgraZanrovi",
                keyColumns: new[] { "VideoIgraId", "ZanrId" },
                keyValues: new object[] { 8, 2 });

            migrationBuilder.DeleteData(
                table: "VideoIgraZanrovi",
                keyColumns: new[] { "VideoIgraId", "ZanrId" },
                keyValues: new object[] { 9, 2 });

            migrationBuilder.DeleteData(
                table: "VideoIgraZanrovi",
                keyColumns: new[] { "VideoIgraId", "ZanrId" },
                keyValues: new object[] { 9, 3 });

            migrationBuilder.DeleteData(
                table: "VideoIgraZanrovi",
                keyColumns: new[] { "VideoIgraId", "ZanrId" },
                keyValues: new object[] { 10, 2 });

            migrationBuilder.DeleteData(
                table: "VideoIgraZanrovi",
                keyColumns: new[] { "VideoIgraId", "ZanrId" },
                keyValues: new object[] { 10, 3 });

            migrationBuilder.DeleteData(
                table: "VideoIgraZanrovi",
                keyColumns: new[] { "VideoIgraId", "ZanrId" },
                keyValues: new object[] { 11, 1 });

            migrationBuilder.DeleteData(
                table: "VideoIgraZanrovi",
                keyColumns: new[] { "VideoIgraId", "ZanrId" },
                keyValues: new object[] { 11, 3 });

            migrationBuilder.DeleteData(
                table: "VideoIgraZanrovi",
                keyColumns: new[] { "VideoIgraId", "ZanrId" },
                keyValues: new object[] { 12, 1 });

            migrationBuilder.DeleteData(
                table: "VideoIgraZanrovi",
                keyColumns: new[] { "VideoIgraId", "ZanrId" },
                keyValues: new object[] { 12, 6 });

            migrationBuilder.DeleteData(
                table: "VideoIgraZanrovi",
                keyColumns: new[] { "VideoIgraId", "ZanrId" },
                keyValues: new object[] { 13, 2 });

            migrationBuilder.DeleteData(
                table: "VideoIgraZanrovi",
                keyColumns: new[] { "VideoIgraId", "ZanrId" },
                keyValues: new object[] { 13, 6 });

            migrationBuilder.DeleteData(
                table: "VideoIgraZanrovi",
                keyColumns: new[] { "VideoIgraId", "ZanrId" },
                keyValues: new object[] { 14, 2 });

            migrationBuilder.DeleteData(
                table: "VideoIgraZanrovi",
                keyColumns: new[] { "VideoIgraId", "ZanrId" },
                keyValues: new object[] { 14, 14 });

            migrationBuilder.DeleteData(
                table: "VideoIgraZanrovi",
                keyColumns: new[] { "VideoIgraId", "ZanrId" },
                keyValues: new object[] { 15, 1 });

            migrationBuilder.DeleteData(
                table: "VideoIgraZanrovi",
                keyColumns: new[] { "VideoIgraId", "ZanrId" },
                keyValues: new object[] { 15, 6 });

            migrationBuilder.DeleteData(
                table: "VideoIgraZanrovi",
                keyColumns: new[] { "VideoIgraId", "ZanrId" },
                keyValues: new object[] { 16, 6 });

            migrationBuilder.DeleteData(
                table: "VideoIgraZanrovi",
                keyColumns: new[] { "VideoIgraId", "ZanrId" },
                keyValues: new object[] { 16, 11 });

            migrationBuilder.DeleteData(
                table: "VideoIgraZanrovi",
                keyColumns: new[] { "VideoIgraId", "ZanrId" },
                keyValues: new object[] { 16, 13 });

            migrationBuilder.DeleteData(
                table: "VideoIgraZanrovi",
                keyColumns: new[] { "VideoIgraId", "ZanrId" },
                keyValues: new object[] { 17, 8 });

            migrationBuilder.DeleteData(
                table: "VideoIgraZanrovi",
                keyColumns: new[] { "VideoIgraId", "ZanrId" },
                keyValues: new object[] { 17, 16 });

            migrationBuilder.DeleteData(
                table: "VideoIgraZanrovi",
                keyColumns: new[] { "VideoIgraId", "ZanrId" },
                keyValues: new object[] { 18, 8 });

            migrationBuilder.DeleteData(
                table: "VideoIgraZanrovi",
                keyColumns: new[] { "VideoIgraId", "ZanrId" },
                keyValues: new object[] { 18, 9 });

            migrationBuilder.DeleteData(
                table: "VideoIgraZanrovi",
                keyColumns: new[] { "VideoIgraId", "ZanrId" },
                keyValues: new object[] { 19, 2 });

            migrationBuilder.DeleteData(
                table: "VideoIgraZanrovi",
                keyColumns: new[] { "VideoIgraId", "ZanrId" },
                keyValues: new object[] { 19, 10 });

            migrationBuilder.DeleteData(
                table: "VideoIgraZanrovi",
                keyColumns: new[] { "VideoIgraId", "ZanrId" },
                keyValues: new object[] { 20, 3 });

            migrationBuilder.DeleteData(
                table: "VideoIgraZanrovi",
                keyColumns: new[] { "VideoIgraId", "ZanrId" },
                keyValues: new object[] { 20, 4 });

            migrationBuilder.DeleteData(
                table: "VideoIgraZanrovi",
                keyColumns: new[] { "VideoIgraId", "ZanrId" },
                keyValues: new object[] { 20, 5 });

            migrationBuilder.DeleteData(
                table: "VideoIgraZanrovi",
                keyColumns: new[] { "VideoIgraId", "ZanrId" },
                keyValues: new object[] { 21, 2 });

            migrationBuilder.DeleteData(
                table: "VideoIgraZanrovi",
                keyColumns: new[] { "VideoIgraId", "ZanrId" },
                keyValues: new object[] { 21, 3 });

            migrationBuilder.DeleteData(
                table: "VideoIgraZanrovi",
                keyColumns: new[] { "VideoIgraId", "ZanrId" },
                keyValues: new object[] { 21, 14 });

            migrationBuilder.DeleteData(
                table: "VideoIgraZanrovi",
                keyColumns: new[] { "VideoIgraId", "ZanrId" },
                keyValues: new object[] { 22, 3 });

            migrationBuilder.DeleteData(
                table: "VideoIgraZanrovi",
                keyColumns: new[] { "VideoIgraId", "ZanrId" },
                keyValues: new object[] { 22, 6 });

            migrationBuilder.DeleteData(
                table: "VideoIgraZanrovi",
                keyColumns: new[] { "VideoIgraId", "ZanrId" },
                keyValues: new object[] { 23, 4 });

            migrationBuilder.DeleteData(
                table: "VideoIgraZanrovi",
                keyColumns: new[] { "VideoIgraId", "ZanrId" },
                keyValues: new object[] { 24, 6 });

            migrationBuilder.DeleteData(
                table: "VideoIgraZanrovi",
                keyColumns: new[] { "VideoIgraId", "ZanrId" },
                keyValues: new object[] { 24, 7 });

            migrationBuilder.DeleteData(
                table: "VideoIgraZanrovi",
                keyColumns: new[] { "VideoIgraId", "ZanrId" },
                keyValues: new object[] { 25, 2 });

            migrationBuilder.DeleteData(
                table: "VideoIgraZanrovi",
                keyColumns: new[] { "VideoIgraId", "ZanrId" },
                keyValues: new object[] { 25, 3 });

            migrationBuilder.DeleteData(
                table: "VideoIgraZanrovi",
                keyColumns: new[] { "VideoIgraId", "ZanrId" },
                keyValues: new object[] { 26, 3 });

            migrationBuilder.DeleteData(
                table: "VideoIgraZanrovi",
                keyColumns: new[] { "VideoIgraId", "ZanrId" },
                keyValues: new object[] { 26, 11 });

            migrationBuilder.DeleteData(
                table: "VideoIgraZanrovi",
                keyColumns: new[] { "VideoIgraId", "ZanrId" },
                keyValues: new object[] { 26, 13 });

            migrationBuilder.DeleteData(
                table: "VideoIgraZanrovi",
                keyColumns: new[] { "VideoIgraId", "ZanrId" },
                keyValues: new object[] { 27, 1 });

            migrationBuilder.DeleteData(
                table: "VideoIgraZanrovi",
                keyColumns: new[] { "VideoIgraId", "ZanrId" },
                keyValues: new object[] { 27, 2 });

            migrationBuilder.DeleteData(
                table: "VideoIgraZanrovi",
                keyColumns: new[] { "VideoIgraId", "ZanrId" },
                keyValues: new object[] { 28, 8 });

            migrationBuilder.DeleteData(
                table: "VideoIgraZanrovi",
                keyColumns: new[] { "VideoIgraId", "ZanrId" },
                keyValues: new object[] { 28, 10 });

            migrationBuilder.DeleteData(
                table: "VideoIgraZanrovi",
                keyColumns: new[] { "VideoIgraId", "ZanrId" },
                keyValues: new object[] { 29, 2 });

            migrationBuilder.DeleteData(
                table: "VideoIgraZanrovi",
                keyColumns: new[] { "VideoIgraId", "ZanrId" },
                keyValues: new object[] { 29, 3 });

            migrationBuilder.DeleteData(
                table: "VideoIgraZanrovi",
                keyColumns: new[] { "VideoIgraId", "ZanrId" },
                keyValues: new object[] { 30, 2 });

            migrationBuilder.DeleteData(
                table: "VideoIgraZanrovi",
                keyColumns: new[] { "VideoIgraId", "ZanrId" },
                keyValues: new object[] { 30, 14 });

            migrationBuilder.DeleteData(
                table: "VideoIgraZanrovi",
                keyColumns: new[] { "VideoIgraId", "ZanrId" },
                keyValues: new object[] { 31, 6 });

            migrationBuilder.DeleteData(
                table: "VideoIgraZanrovi",
                keyColumns: new[] { "VideoIgraId", "ZanrId" },
                keyValues: new object[] { 31, 11 });

            migrationBuilder.DeleteData(
                table: "VideoIgraZanrovi",
                keyColumns: new[] { "VideoIgraId", "ZanrId" },
                keyValues: new object[] { 32, 12 });

            migrationBuilder.DeleteData(
                table: "VideoIgraZanrovi",
                keyColumns: new[] { "VideoIgraId", "ZanrId" },
                keyValues: new object[] { 33, 1 });

            migrationBuilder.DeleteData(
                table: "VideoIgraZanrovi",
                keyColumns: new[] { "VideoIgraId", "ZanrId" },
                keyValues: new object[] { 33, 2 });

            migrationBuilder.DeleteData(
                table: "VideoIgraZanrovi",
                keyColumns: new[] { "VideoIgraId", "ZanrId" },
                keyValues: new object[] { 34, 2 });

            migrationBuilder.DeleteData(
                table: "VideoIgraZanrovi",
                keyColumns: new[] { "VideoIgraId", "ZanrId" },
                keyValues: new object[] { 35, 1 });

            migrationBuilder.DeleteData(
                table: "VideoIgraZanrovi",
                keyColumns: new[] { "VideoIgraId", "ZanrId" },
                keyValues: new object[] { 35, 2 });

            migrationBuilder.DeleteData(
                table: "VideoIgraZanrovi",
                keyColumns: new[] { "VideoIgraId", "ZanrId" },
                keyValues: new object[] { 36, 3 });

            migrationBuilder.DeleteData(
                table: "VideoIgraZanrovi",
                keyColumns: new[] { "VideoIgraId", "ZanrId" },
                keyValues: new object[] { 37, 2 });

            migrationBuilder.DeleteData(
                table: "VideoIgraZanrovi",
                keyColumns: new[] { "VideoIgraId", "ZanrId" },
                keyValues: new object[] { 37, 3 });

            migrationBuilder.DeleteData(
                table: "VideoIgraZanrovi",
                keyColumns: new[] { "VideoIgraId", "ZanrId" },
                keyValues: new object[] { 37, 13 });

            migrationBuilder.DeleteData(
                table: "VideoIgraZanrovi",
                keyColumns: new[] { "VideoIgraId", "ZanrId" },
                keyValues: new object[] { 38, 2 });

            migrationBuilder.DeleteData(
                table: "VideoIgraZanrovi",
                keyColumns: new[] { "VideoIgraId", "ZanrId" },
                keyValues: new object[] { 38, 6 });

            migrationBuilder.DeleteData(
                table: "VideoIgraZanrovi",
                keyColumns: new[] { "VideoIgraId", "ZanrId" },
                keyValues: new object[] { 39, 10 });

            migrationBuilder.DeleteData(
                table: "VideoIgraZanrovi",
                keyColumns: new[] { "VideoIgraId", "ZanrId" },
                keyValues: new object[] { 40, 7 });

            migrationBuilder.DeleteData(
                table: "VideoIgraZanrovi",
                keyColumns: new[] { "VideoIgraId", "ZanrId" },
                keyValues: new object[] { 41, 8 });

            migrationBuilder.DeleteData(
                table: "VideoIgraZanrovi",
                keyColumns: new[] { "VideoIgraId", "ZanrId" },
                keyValues: new object[] { 42, 2 });

            migrationBuilder.DeleteData(
                table: "VideoIgraZanrovi",
                keyColumns: new[] { "VideoIgraId", "ZanrId" },
                keyValues: new object[] { 42, 3 });

            migrationBuilder.DeleteData(
                table: "VideoIgraZanrovi",
                keyColumns: new[] { "VideoIgraId", "ZanrId" },
                keyValues: new object[] { 43, 3 });

            migrationBuilder.DeleteData(
                table: "VideoIgraZanrovi",
                keyColumns: new[] { "VideoIgraId", "ZanrId" },
                keyValues: new object[] { 43, 4 });

            migrationBuilder.DeleteData(
                table: "VideoIgraZanrovi",
                keyColumns: new[] { "VideoIgraId", "ZanrId" },
                keyValues: new object[] { 44, 6 });

            migrationBuilder.DeleteData(
                table: "VideoIgraZanrovi",
                keyColumns: new[] { "VideoIgraId", "ZanrId" },
                keyValues: new object[] { 44, 11 });

            migrationBuilder.DeleteData(
                table: "VideoIgraZanrovi",
                keyColumns: new[] { "VideoIgraId", "ZanrId" },
                keyValues: new object[] { 45, 7 });

            migrationBuilder.DeleteData(
                table: "VideoIgraZanrovi",
                keyColumns: new[] { "VideoIgraId", "ZanrId" },
                keyValues: new object[] { 46, 8 });

            migrationBuilder.DeleteData(
                table: "VideoIgraZanrovi",
                keyColumns: new[] { "VideoIgraId", "ZanrId" },
                keyValues: new object[] { 46, 9 });

            migrationBuilder.DeleteData(
                table: "VideoIgraZanrovi",
                keyColumns: new[] { "VideoIgraId", "ZanrId" },
                keyValues: new object[] { 47, 7 });

            migrationBuilder.DeleteData(
                table: "VideoIgraZanrovi",
                keyColumns: new[] { "VideoIgraId", "ZanrId" },
                keyValues: new object[] { 48, 6 });

            migrationBuilder.DeleteData(
                table: "VideoIgraZanrovi",
                keyColumns: new[] { "VideoIgraId", "ZanrId" },
                keyValues: new object[] { 49, 9 });

            migrationBuilder.DeleteData(
                table: "VideoIgraZanrovi",
                keyColumns: new[] { "VideoIgraId", "ZanrId" },
                keyValues: new object[] { 50, 2 });

            migrationBuilder.DeleteData(
                table: "VideoIgraZanrovi",
                keyColumns: new[] { "VideoIgraId", "ZanrId" },
                keyValues: new object[] { 50, 14 });

            migrationBuilder.DeleteData(
                table: "VideoIgraZanrovi",
                keyColumns: new[] { "VideoIgraId", "ZanrId" },
                keyValues: new object[] { 51, 6 });

            migrationBuilder.DeleteData(
                table: "VideoIgraZanrovi",
                keyColumns: new[] { "VideoIgraId", "ZanrId" },
                keyValues: new object[] { 52, 7 });

            migrationBuilder.DeleteData(
                table: "VideoIgraZanrovi",
                keyColumns: new[] { "VideoIgraId", "ZanrId" },
                keyValues: new object[] { 53, 1 });

            migrationBuilder.DeleteData(
                table: "VideoIgraZanrovi",
                keyColumns: new[] { "VideoIgraId", "ZanrId" },
                keyValues: new object[] { 53, 2 });

            migrationBuilder.DeleteData(
                table: "VideoIgraZanrovi",
                keyColumns: new[] { "VideoIgraId", "ZanrId" },
                keyValues: new object[] { 54, 1 });

            migrationBuilder.DeleteData(
                table: "VideoIgraZanrovi",
                keyColumns: new[] { "VideoIgraId", "ZanrId" },
                keyValues: new object[] { 54, 3 });

            migrationBuilder.DeleteData(
                table: "VideoIgraZanrovi",
                keyColumns: new[] { "VideoIgraId", "ZanrId" },
                keyValues: new object[] { 55, 12 });

            migrationBuilder.DeleteData(
                table: "VideoIgraZanrovi",
                keyColumns: new[] { "VideoIgraId", "ZanrId" },
                keyValues: new object[] { 56, 4 });

            migrationBuilder.DeleteData(
                table: "VideoIgraZanrovi",
                keyColumns: new[] { "VideoIgraId", "ZanrId" },
                keyValues: new object[] { 57, 7 });

            migrationBuilder.DeleteData(
                table: "VideoIgraZanrovi",
                keyColumns: new[] { "VideoIgraId", "ZanrId" },
                keyValues: new object[] { 57, 8 });

            migrationBuilder.DeleteData(
                table: "VideoIgraZanrovi",
                keyColumns: new[] { "VideoIgraId", "ZanrId" },
                keyValues: new object[] { 57, 9 });

            migrationBuilder.DeleteData(
                table: "VideoIgraZanrovi",
                keyColumns: new[] { "VideoIgraId", "ZanrId" },
                keyValues: new object[] { 58, 7 });

            migrationBuilder.DeleteData(
                table: "VideoIgraZanrovi",
                keyColumns: new[] { "VideoIgraId", "ZanrId" },
                keyValues: new object[] { 59, 2 });

            migrationBuilder.DeleteData(
                table: "VideoIgraZanrovi",
                keyColumns: new[] { "VideoIgraId", "ZanrId" },
                keyValues: new object[] { 59, 14 });

            migrationBuilder.DeleteData(
                table: "VideoIgraZanrovi",
                keyColumns: new[] { "VideoIgraId", "ZanrId" },
                keyValues: new object[] { 60, 3 });

            migrationBuilder.DeleteData(
                table: "VideoIgraZanrovi",
                keyColumns: new[] { "VideoIgraId", "ZanrId" },
                keyValues: new object[] { 60, 11 });

            migrationBuilder.DeleteData(
                table: "VideoIgraZanrovi",
                keyColumns: new[] { "VideoIgraId", "ZanrId" },
                keyValues: new object[] { 61, 2 });

            migrationBuilder.DeleteData(
                table: "VideoIgraZanrovi",
                keyColumns: new[] { "VideoIgraId", "ZanrId" },
                keyValues: new object[] { 62, 2 });

            migrationBuilder.DeleteData(
                table: "VideoIgraZanrovi",
                keyColumns: new[] { "VideoIgraId", "ZanrId" },
                keyValues: new object[] { 62, 8 });

            migrationBuilder.DeleteData(
                table: "VideoIgraZanrovi",
                keyColumns: new[] { "VideoIgraId", "ZanrId" },
                keyValues: new object[] { 62, 15 });

            migrationBuilder.DeleteData(
                table: "VideoIgraZanrovi",
                keyColumns: new[] { "VideoIgraId", "ZanrId" },
                keyValues: new object[] { 63, 5 });

            migrationBuilder.DeleteData(
                table: "VideoIgraZanrovi",
                keyColumns: new[] { "VideoIgraId", "ZanrId" },
                keyValues: new object[] { 64, 3 });

            migrationBuilder.DeleteData(
                table: "VideoIgraZanrovi",
                keyColumns: new[] { "VideoIgraId", "ZanrId" },
                keyValues: new object[] { 64, 5 });

            migrationBuilder.DeleteData(
                table: "VideoIgraZanrovi",
                keyColumns: new[] { "VideoIgraId", "ZanrId" },
                keyValues: new object[] { 65, 3 });

            migrationBuilder.DeleteData(
                table: "VideoIgraZanrovi",
                keyColumns: new[] { "VideoIgraId", "ZanrId" },
                keyValues: new object[] { 65, 5 });

            migrationBuilder.DeleteData(
                table: "VideoIgraZanrovi",
                keyColumns: new[] { "VideoIgraId", "ZanrId" },
                keyValues: new object[] { 66, 3 });

            migrationBuilder.DeleteData(
                table: "VideoIgraZanrovi",
                keyColumns: new[] { "VideoIgraId", "ZanrId" },
                keyValues: new object[] { 67, 8 });

            migrationBuilder.DeleteData(
                table: "VideoIgraZanrovi",
                keyColumns: new[] { "VideoIgraId", "ZanrId" },
                keyValues: new object[] { 68, 2 });

            migrationBuilder.DeleteData(
                table: "VideoIgraZanrovi",
                keyColumns: new[] { "VideoIgraId", "ZanrId" },
                keyValues: new object[] { 68, 7 });

            migrationBuilder.DeleteData(
                table: "VideoIgraZanrovi",
                keyColumns: new[] { "VideoIgraId", "ZanrId" },
                keyValues: new object[] { 69, 1 });

            migrationBuilder.DeleteData(
                table: "VideoIgraZanrovi",
                keyColumns: new[] { "VideoIgraId", "ZanrId" },
                keyValues: new object[] { 69, 7 });

            migrationBuilder.DeleteData(
                table: "VideoIgraZanrovi",
                keyColumns: new[] { "VideoIgraId", "ZanrId" },
                keyValues: new object[] { 70, 7 });

            migrationBuilder.DeleteData(
                table: "VideoIgraZanrovi",
                keyColumns: new[] { "VideoIgraId", "ZanrId" },
                keyValues: new object[] { 70, 8 });

            migrationBuilder.DeleteData(
                table: "VideoIgraZanrovi",
                keyColumns: new[] { "VideoIgraId", "ZanrId" },
                keyValues: new object[] { 71, 1 });

            migrationBuilder.DeleteData(
                table: "VideoIgraZanrovi",
                keyColumns: new[] { "VideoIgraId", "ZanrId" },
                keyValues: new object[] { 71, 8 });

            migrationBuilder.DeleteData(
                table: "VideoIgraZanrovi",
                keyColumns: new[] { "VideoIgraId", "ZanrId" },
                keyValues: new object[] { 72, 2 });

            migrationBuilder.DeleteData(
                table: "VideoIgraZanrovi",
                keyColumns: new[] { "VideoIgraId", "ZanrId" },
                keyValues: new object[] { 72, 3 });

            migrationBuilder.DeleteData(
                table: "VideoIgraZanrovi",
                keyColumns: new[] { "VideoIgraId", "ZanrId" },
                keyValues: new object[] { 72, 4 });

            migrationBuilder.DeleteData(
                table: "VideoIgraZanrovi",
                keyColumns: new[] { "VideoIgraId", "ZanrId" },
                keyValues: new object[] { 73, 2 });

            migrationBuilder.DeleteData(
                table: "VideoIgraZanrovi",
                keyColumns: new[] { "VideoIgraId", "ZanrId" },
                keyValues: new object[] { 73, 15 });

            migrationBuilder.DeleteData(
                table: "VideoIgraZanrovi",
                keyColumns: new[] { "VideoIgraId", "ZanrId" },
                keyValues: new object[] { 74, 1 });

            migrationBuilder.DeleteData(
                table: "VideoIgraZanrovi",
                keyColumns: new[] { "VideoIgraId", "ZanrId" },
                keyValues: new object[] { 74, 3 });

            migrationBuilder.DeleteData(
                table: "VideoIgraZanrovi",
                keyColumns: new[] { "VideoIgraId", "ZanrId" },
                keyValues: new object[] { 74, 7 });

            migrationBuilder.DeleteData(
                table: "VideoIgraZanrovi",
                keyColumns: new[] { "VideoIgraId", "ZanrId" },
                keyValues: new object[] { 75, 13 });

            migrationBuilder.DeleteData(
                table: "VideoIgraZanrovi",
                keyColumns: new[] { "VideoIgraId", "ZanrId" },
                keyValues: new object[] { 75, 16 });

            migrationBuilder.DeleteData(
                table: "VideoIgraZanrovi",
                keyColumns: new[] { "VideoIgraId", "ZanrId" },
                keyValues: new object[] { 76, 3 });

            migrationBuilder.DeleteData(
                table: "VideoIgraZanrovi",
                keyColumns: new[] { "VideoIgraId", "ZanrId" },
                keyValues: new object[] { 76, 16 });

            migrationBuilder.DeleteData(
                table: "VideoIgraZanrovi",
                keyColumns: new[] { "VideoIgraId", "ZanrId" },
                keyValues: new object[] { 77, 7 });

            migrationBuilder.DeleteData(
                table: "VideoIgraZanrovi",
                keyColumns: new[] { "VideoIgraId", "ZanrId" },
                keyValues: new object[] { 77, 8 });

            migrationBuilder.DeleteData(
                table: "VideoIgraZanrovi",
                keyColumns: new[] { "VideoIgraId", "ZanrId" },
                keyValues: new object[] { 77, 13 });

            migrationBuilder.DeleteData(
                table: "VideoIgraZanrovi",
                keyColumns: new[] { "VideoIgraId", "ZanrId" },
                keyValues: new object[] { 78, 7 });

            migrationBuilder.DeleteData(
                table: "VideoIgraZanrovi",
                keyColumns: new[] { "VideoIgraId", "ZanrId" },
                keyValues: new object[] { 78, 13 });

            migrationBuilder.DeleteData(
                table: "VideoIgraZanrovi",
                keyColumns: new[] { "VideoIgraId", "ZanrId" },
                keyValues: new object[] { 79, 8 });

            migrationBuilder.DeleteData(
                table: "VideoIgraZanrovi",
                keyColumns: new[] { "VideoIgraId", "ZanrId" },
                keyValues: new object[] { 79, 16 });

            migrationBuilder.DeleteData(
                table: "VideoIgraZanrovi",
                keyColumns: new[] { "VideoIgraId", "ZanrId" },
                keyValues: new object[] { 80, 10 });

            migrationBuilder.DeleteData(
                table: "VideoIgre",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "VideoIgre",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "VideoIgre",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "VideoIgre",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "VideoIgre",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "VideoIgre",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "VideoIgre",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "VideoIgre",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "VideoIgre",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "VideoIgre",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "VideoIgre",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "VideoIgre",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "VideoIgre",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "VideoIgre",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "VideoIgre",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "VideoIgre",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "VideoIgre",
                keyColumn: "Id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "VideoIgre",
                keyColumn: "Id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "VideoIgre",
                keyColumn: "Id",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "VideoIgre",
                keyColumn: "Id",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "VideoIgre",
                keyColumn: "Id",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "VideoIgre",
                keyColumn: "Id",
                keyValue: 28);

            migrationBuilder.DeleteData(
                table: "VideoIgre",
                keyColumn: "Id",
                keyValue: 29);

            migrationBuilder.DeleteData(
                table: "VideoIgre",
                keyColumn: "Id",
                keyValue: 30);

            migrationBuilder.DeleteData(
                table: "VideoIgre",
                keyColumn: "Id",
                keyValue: 31);

            migrationBuilder.DeleteData(
                table: "VideoIgre",
                keyColumn: "Id",
                keyValue: 32);

            migrationBuilder.DeleteData(
                table: "VideoIgre",
                keyColumn: "Id",
                keyValue: 33);

            migrationBuilder.DeleteData(
                table: "VideoIgre",
                keyColumn: "Id",
                keyValue: 34);

            migrationBuilder.DeleteData(
                table: "VideoIgre",
                keyColumn: "Id",
                keyValue: 35);

            migrationBuilder.DeleteData(
                table: "VideoIgre",
                keyColumn: "Id",
                keyValue: 36);

            migrationBuilder.DeleteData(
                table: "VideoIgre",
                keyColumn: "Id",
                keyValue: 37);

            migrationBuilder.DeleteData(
                table: "VideoIgre",
                keyColumn: "Id",
                keyValue: 38);

            migrationBuilder.DeleteData(
                table: "VideoIgre",
                keyColumn: "Id",
                keyValue: 39);

            migrationBuilder.DeleteData(
                table: "VideoIgre",
                keyColumn: "Id",
                keyValue: 40);

            migrationBuilder.DeleteData(
                table: "VideoIgre",
                keyColumn: "Id",
                keyValue: 41);

            migrationBuilder.DeleteData(
                table: "VideoIgre",
                keyColumn: "Id",
                keyValue: 42);

            migrationBuilder.DeleteData(
                table: "VideoIgre",
                keyColumn: "Id",
                keyValue: 43);

            migrationBuilder.DeleteData(
                table: "VideoIgre",
                keyColumn: "Id",
                keyValue: 44);

            migrationBuilder.DeleteData(
                table: "VideoIgre",
                keyColumn: "Id",
                keyValue: 45);

            migrationBuilder.DeleteData(
                table: "VideoIgre",
                keyColumn: "Id",
                keyValue: 46);

            migrationBuilder.DeleteData(
                table: "VideoIgre",
                keyColumn: "Id",
                keyValue: 47);

            migrationBuilder.DeleteData(
                table: "VideoIgre",
                keyColumn: "Id",
                keyValue: 48);

            migrationBuilder.DeleteData(
                table: "VideoIgre",
                keyColumn: "Id",
                keyValue: 49);

            migrationBuilder.DeleteData(
                table: "VideoIgre",
                keyColumn: "Id",
                keyValue: 50);

            migrationBuilder.DeleteData(
                table: "VideoIgre",
                keyColumn: "Id",
                keyValue: 51);

            migrationBuilder.DeleteData(
                table: "VideoIgre",
                keyColumn: "Id",
                keyValue: 52);

            migrationBuilder.DeleteData(
                table: "VideoIgre",
                keyColumn: "Id",
                keyValue: 53);

            migrationBuilder.DeleteData(
                table: "VideoIgre",
                keyColumn: "Id",
                keyValue: 54);

            migrationBuilder.DeleteData(
                table: "VideoIgre",
                keyColumn: "Id",
                keyValue: 55);

            migrationBuilder.DeleteData(
                table: "VideoIgre",
                keyColumn: "Id",
                keyValue: 56);

            migrationBuilder.DeleteData(
                table: "VideoIgre",
                keyColumn: "Id",
                keyValue: 57);

            migrationBuilder.DeleteData(
                table: "VideoIgre",
                keyColumn: "Id",
                keyValue: 58);

            migrationBuilder.DeleteData(
                table: "VideoIgre",
                keyColumn: "Id",
                keyValue: 59);

            migrationBuilder.DeleteData(
                table: "VideoIgre",
                keyColumn: "Id",
                keyValue: 60);

            migrationBuilder.DeleteData(
                table: "VideoIgre",
                keyColumn: "Id",
                keyValue: 61);

            migrationBuilder.DeleteData(
                table: "VideoIgre",
                keyColumn: "Id",
                keyValue: 62);

            migrationBuilder.DeleteData(
                table: "VideoIgre",
                keyColumn: "Id",
                keyValue: 63);

            migrationBuilder.DeleteData(
                table: "VideoIgre",
                keyColumn: "Id",
                keyValue: 64);

            migrationBuilder.DeleteData(
                table: "VideoIgre",
                keyColumn: "Id",
                keyValue: 65);

            migrationBuilder.DeleteData(
                table: "VideoIgre",
                keyColumn: "Id",
                keyValue: 66);

            migrationBuilder.DeleteData(
                table: "VideoIgre",
                keyColumn: "Id",
                keyValue: 67);

            migrationBuilder.DeleteData(
                table: "VideoIgre",
                keyColumn: "Id",
                keyValue: 68);

            migrationBuilder.DeleteData(
                table: "VideoIgre",
                keyColumn: "Id",
                keyValue: 69);

            migrationBuilder.DeleteData(
                table: "VideoIgre",
                keyColumn: "Id",
                keyValue: 70);

            migrationBuilder.DeleteData(
                table: "VideoIgre",
                keyColumn: "Id",
                keyValue: 71);

            migrationBuilder.DeleteData(
                table: "VideoIgre",
                keyColumn: "Id",
                keyValue: 72);

            migrationBuilder.DeleteData(
                table: "VideoIgre",
                keyColumn: "Id",
                keyValue: 73);

            migrationBuilder.DeleteData(
                table: "VideoIgre",
                keyColumn: "Id",
                keyValue: 74);

            migrationBuilder.DeleteData(
                table: "VideoIgre",
                keyColumn: "Id",
                keyValue: 75);

            migrationBuilder.DeleteData(
                table: "VideoIgre",
                keyColumn: "Id",
                keyValue: 76);

            migrationBuilder.DeleteData(
                table: "VideoIgre",
                keyColumn: "Id",
                keyValue: 77);

            migrationBuilder.DeleteData(
                table: "VideoIgre",
                keyColumn: "Id",
                keyValue: 78);

            migrationBuilder.DeleteData(
                table: "VideoIgre",
                keyColumn: "Id",
                keyValue: 79);

            migrationBuilder.DeleteData(
                table: "VideoIgre",
                keyColumn: "Id",
                keyValue: 80);

            migrationBuilder.DeleteData(
                table: "Zanrovi",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Zanrovi",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Zanrovi",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Zanrovi",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Zanrovi",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Zanrovi",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Zanrovi",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Zanrovi",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Zanrovi",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Zanrovi",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Izdavaci",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Izdavaci",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Izdavaci",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Izdavaci",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Izdavaci",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Izdavaci",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Izdavaci",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Izdavaci",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Izdavaci",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Izdavaci",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Izdavaci",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Izdavaci",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Izdavaci",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Izdavaci",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Izdavaci",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Izdavaci",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "Izdavaci",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "Izdavaci",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "Izdavaci",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "Izdavaci",
                keyColumn: "Id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "Izdavaci",
                keyColumn: "Id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "Izdavaci",
                keyColumn: "Id",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "Izdavaci",
                keyColumn: "Id",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "Izdavaci",
                keyColumn: "Id",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "Izdavaci",
                keyColumn: "Id",
                keyValue: 28);

            migrationBuilder.UpdateData(
                table: "Izdavaci",
                keyColumn: "Id",
                keyValue: 1,
                column: "Drzava",
                value: "Poljska");

            migrationBuilder.UpdateData(
                table: "Izdavaci",
                keyColumn: "Id",
                keyValue: 3,
                column: "Drzava",
                value: "SAD");

            migrationBuilder.UpdateData(
                table: "VideoIgre",
                keyColumn: "Id",
                keyValue: 1,
                column: "Opis",
                value: "Epska igra uloga otvorenog sveta u kojoj lovac na cudovista trazi izgubljeno dete.");

            migrationBuilder.UpdateData(
                table: "VideoIgre",
                keyColumn: "Id",
                keyValue: 2,
                column: "Opis",
                value: "Igra uloga u futuristickom gradu punom implantata, korporacija i kriminala.");

            migrationBuilder.UpdateData(
                table: "VideoIgre",
                keyColumn: "Id",
                keyValue: 3,
                column: "Opis",
                value: "Avantura otvorenog sveta u kojoj junak istrazuje kraljevstvo i spasava princezu.");

            migrationBuilder.UpdateData(
                table: "VideoIgre",
                keyColumn: "Id",
                keyValue: 4,
                column: "Opis",
                value: "Sarena platformska avantura u kojoj Mario putuje kroz razlicita kraljevstva.");

            migrationBuilder.UpdateData(
                table: "VideoIgre",
                keyColumn: "Id",
                keyValue: 5,
                column: "Opis",
                value: "Logicka igra u kojoj se zagonetke u laboratoriji resavaju pomocu portala.");

            migrationBuilder.UpdateData(
                table: "VideoIgre",
                keyColumn: "Id",
                keyValue: 6,
                column: "Opis",
                value: "Pucacina iz prvog lica o otporu protiv vanzemaljske okupacije.");

            migrationBuilder.UpdateData(
                table: "Zanrovi",
                keyColumn: "Id",
                keyValue: 2,
                column: "Naziv",
                value: "Akcija");

            migrationBuilder.UpdateData(
                table: "Zanrovi",
                keyColumn: "Id",
                keyValue: 3,
                column: "Naziv",
                value: "Avantura");

            migrationBuilder.UpdateData(
                table: "Zanrovi",
                keyColumn: "Id",
                keyValue: 6,
                column: "Naziv",
                value: "Pucacina");
        }
    }
}
