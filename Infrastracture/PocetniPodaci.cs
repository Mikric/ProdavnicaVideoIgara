using Domain;

namespace Infrastructure
{
    public static class PocetniPodaci
    {
        public static readonly Izdavac[] Izdavaci =
        [
            new() { Id = 1, Naziv = "CD Projekt Red", Drzava = "Poland" },
            new() { Id = 2, Naziv = "Nintendo", Drzava = "Japan" },
            new() { Id = 3, Naziv = "Valve", Drzava = "USA" },
            new() { Id = 4, Naziv = "Rockstar Games", Drzava = "USA" },
            new() { Id = 5, Naziv = "Bethesda Softworks", Drzava = "USA" },
            new() { Id = 6, Naziv = "Electronic Arts", Drzava = "USA" },
            new() { Id = 7, Naziv = "Ubisoft", Drzava = "France" },
            new() { Id = 8, Naziv = "Sony Interactive Entertainment", Drzava = "USA" },
            new() { Id = 9, Naziv = "Capcom", Drzava = "Japan" },
            new() { Id = 10, Naziv = "Square Enix", Drzava = "Japan" },
            new() { Id = 11, Naziv = "Xbox Game Studios", Drzava = "USA" },
            new() { Id = 12, Naziv = "2K", Drzava = "USA" },
            new() { Id = 13, Naziv = "Activision", Drzava = "USA" },
            new() { Id = 14, Naziv = "Blizzard Entertainment", Drzava = "USA" },
            new() { Id = 15, Naziv = "Bandai Namco Entertainment", Drzava = "Japan" },
            new() { Id = 16, Naziv = "Sega", Drzava = "Japan" },
            new() { Id = 17, Naziv = "Konami", Drzava = "Japan" },
            new() { Id = 18, Naziv = "Devolver Digital", Drzava = "USA" },
            new() { Id = 19, Naziv = "Annapurna Interactive", Drzava = "USA" },
            new() { Id = 20, Naziv = "Team17", Drzava = "United Kingdom" },
            new() { Id = 21, Naziv = "Paradox Interactive", Drzava = "Sweden" },
            new() { Id = 22, Naziv = "ConcernedApe", Drzava = "USA" },
            new() { Id = 23, Naziv = "Team Cherry", Drzava = "Australia" },
            new() { Id = 24, Naziv = "Supergiant Games", Drzava = "USA" },
            new() { Id = 25, Naziv = "Larian Studios", Drzava = "Belgium" },
            new() { Id = 26, Naziv = "Mojang Studios", Drzava = "Sweden" },
            new() { Id = 27, Naziv = "Re-Logic", Drzava = "USA" },
            new() { Id = 28, Naziv = "11 bit studios", Drzava = "Poland" },
        ];

        public static readonly Zanr[] Zanrovi =
        [
            new() { Id = 1, Naziv = "RPG" },
            new() { Id = 2, Naziv = "Action" },
            new() { Id = 3, Naziv = "Adventure" },
            new() { Id = 4, Naziv = "Platformer" },
            new() { Id = 5, Naziv = "Puzzle" },
            new() { Id = 6, Naziv = "Shooter" },
            new() { Id = 7, Naziv = "Strategy" },
            new() { Id = 8, Naziv = "Simulation" },
            new() { Id = 9, Naziv = "Sports" },
            new() { Id = 10, Naziv = "Racing" },
            new() { Id = 11, Naziv = "Horror" },
            new() { Id = 12, Naziv = "Fighting" },
            new() { Id = 13, Naziv = "Survival" },
            new() { Id = 14, Naziv = "Stealth" },
            new() { Id = 15, Naziv = "Roguelike" },
            new() { Id = 16, Naziv = "Sandbox" },
        ];

        public static readonly VideoIgra[] VideoIgre =
        [
            new() { Id = 1, Naziv = "The Witcher 3", GodinaIzdavanja = 2015, Cena = 39.99m, IzdavacId = 1,
                Opis = "A monster hunter for hire crosses a war-torn open world in search of a missing girl he raised as his daughter." },
            new() { Id = 2, Naziv = "Cyberpunk 2077", GodinaIzdavanja = 2020, Cena = 49.99m, IzdavacId = 1,
                Opis = "A mercenary with cybernetic implants chases immortality in a neon megacity ruled by corporations and gangs." },
            new() { Id = 3, Naziv = "Zelda: Breath of the Wild", GodinaIzdavanja = 2017, Cena = 59.99m, IzdavacId = 2,
                Opis = "A hero wakes after a hundred years, explores a ruined kingdom and sets out to save the princess from an ancient evil." },
            new() { Id = 4, Naziv = "Super Mario Odyssey", GodinaIzdavanja = 2017, Cena = 49.99m, IzdavacId = 2,
                Opis = "A cheerful plumber travels between colorful kingdoms and takes control of enemies by throwing his magical hat." },
            new() { Id = 5, Naziv = "Portal 2", GodinaIzdavanja = 2011, Cena = 9.99m, IzdavacId = 3,
                Opis = "A test subject escapes an underground laboratory by solving spatial riddles with a gun that links two distant surfaces." },
            new() { Id = 6, Naziv = "Half-Life 2", GodinaIzdavanja = 2004, Cena = 9.99m, IzdavacId = 3,
                Opis = "A silent physicist joins the resistance against an alien empire that has occupied the Earth." },
            new() { Id = 7, Naziv = "Elden Ring", GodinaIzdavanja = 2022, Cena = 59.99m, IzdavacId = 15,
                Opis = "An exiled warrior roams a vast shattered land, defeats demigods in punishing battles and seeks to become its new lord." },
            new() { Id = 8, Naziv = "Dark Souls III", GodinaIzdavanja = 2016, Cena = 59.99m, IzdavacId = 15,
                Opis = "A cursed undead fights brutal bosses in a dying gothic realm where every mistake is punished and the fire is fading." },
            new() { Id = 9, Naziv = "Grand Theft Auto V", GodinaIzdavanja = 2013, Cena = 29.99m, IzdavacId = 4,
                Opis = "Three criminals plan daring bank heists and cause chaos across a sunny satirical city." },
            new() { Id = 10, Naziv = "Red Dead Redemption 2", GodinaIzdavanja = 2018, Cena = 59.99m, IzdavacId = 4,
                Opis = "An aging outlaw rides with his gang through the last days of the Wild West while the law closes in." },
            new() { Id = 11, Naziv = "The Elder Scrolls V: Skyrim", GodinaIzdavanja = 2011, Cena = 39.99m, IzdavacId = 5,
                Opis = "A prisoner in a snowy northern province learns to absorb dragon souls and shout with the power of an ancient language." },
            new() { Id = 12, Naziv = "Fallout 4", GodinaIzdavanja = 2015, Cena = 19.99m, IzdavacId = 5,
                Opis = "A parent leaves an underground vault two centuries after a nuclear war to search for a kidnapped son in the wasteland." },
            new() { Id = 13, Naziv = "Doom Eternal", GodinaIzdavanja = 2020, Cena = 39.99m, IzdavacId = 5,
                Opis = "A furious lone marine tears through armies of demons from hell with shotguns and a chainsaw to heavy metal music." },
            new() { Id = 14, Naziv = "Dishonored 2", GodinaIzdavanja = 2016, Cena = 29.99m, IzdavacId = 5,
                Opis = "A dethroned empress sneaks through a plague-ridden coastal city and uses supernatural powers to take back her crown." },
            new() { Id = 15, Naziv = "Mass Effect 2", GodinaIzdavanja = 2010, Cena = 19.99m, IzdavacId = 6,
                Opis = "A starship commander recruits a team of specialists for a suicide mission against aliens who abduct human colonies." },
            new() { Id = 16, Naziv = "Dead Space", GodinaIzdavanja = 2008, Cena = 19.99m, IzdavacId = 6,
                Opis = "An engineer is trapped on a silent mining spaceship where the crew has turned into mutated corpses." },
            new() { Id = 17, Naziv = "The Sims 4", GodinaIzdavanja = 2014, Cena = 0.99m, IzdavacId = 6,
                Opis = "Create people, build their homes and guide their careers, friendships and love lives day after day." },
            new() { Id = 18, Naziv = "EA Sports FC 24", GodinaIzdavanja = 2023, Cena = 69.99m, IzdavacId = 6,
                Opis = "Lead real football clubs and stars through leagues and cups in licensed stadiums." },
            new() { Id = 19, Naziv = "Need for Speed: Most Wanted", GodinaIzdavanja = 2005, Cena = 14.99m, IzdavacId = 6,
                Opis = "An illegal street driver climbs a blacklist of rivals while escaping aggressive police chases." },
            new() { Id = 20, Naziv = "It Takes Two", GodinaIzdavanja = 2021, Cena = 39.99m, IzdavacId = 6,
                Opis = "A divorcing couple is turned into tiny dolls and must cooperate to repair their relationship, made only for two players." },
            new() { Id = 21, Naziv = "Assassin's Creed II", GodinaIzdavanja = 2009, Cena = 19.99m, IzdavacId = 7,
                Opis = "A young nobleman in Renaissance Italy avenges his murdered family by joining a secret order of hooded killers." },
            new() { Id = 22, Naziv = "Far Cry 3", GodinaIzdavanja = 2012, Cena = 19.99m, IzdavacId = 7,
                Opis = "A tourist stranded on a tropical island hunts pirates to free his captured friends and slowly loses his sanity." },
            new() { Id = 23, Naziv = "Rayman Legends", GodinaIzdavanja = 2013, Cena = 29.99m, IzdavacId = 7,
                Opis = "A limbless hero and his funny friends run and jump through hand-painted worlds, some of them in rhythm with songs." },
            new() { Id = 24, Naziv = "Rainbow Six Siege", GodinaIzdavanja = 2015, Cena = 19.99m, IzdavacId = 7,
                Opis = "Two small teams of counter-terrorist operators attack and defend buildings with gadgets, planning and destructible walls." },
            new() { Id = 25, Naziv = "God of War", GodinaIzdavanja = 2018, Cena = 49.99m, IzdavacId = 8,
                Opis = "A former Greek god and his young son carry the ashes of the boy's mother through the realms of Norse mythology." },
            new() { Id = 26, Naziv = "The Last of Us", GodinaIzdavanja = 2013, Cena = 39.99m, IzdavacId = 8,
                Opis = "A hardened smuggler escorts a teenage girl across a country destroyed by a fungal infection that turns people into monsters." },
            new() { Id = 27, Naziv = "Horizon Zero Dawn", GodinaIzdavanja = 2017, Cena = 49.99m, IzdavacId = 8,
                Opis = "A tribal archer hunts animal-like machines in a distant future where nature has reclaimed the old cities." },
            new() { Id = 28, Naziv = "Gran Turismo 7", GodinaIzdavanja = 2022, Cena = 69.99m, IzdavacId = 8,
                Opis = "Collect, tune and drive hundreds of authentic cars on famous circuits with realistic physics." },
            new() { Id = 29, Naziv = "Marvel's Spider-Man", GodinaIzdavanja = 2018, Cena = 39.99m, IzdavacId = 8,
                Opis = "A superhero swings between the skyscrapers of New York and balances crime fighting with his private life." },
            new() { Id = 30, Naziv = "Ghost of Tsushima", GodinaIzdavanja = 2020, Cena = 59.99m, IzdavacId = 8,
                Opis = "A lone samurai abandons his code of honor to defend his island from the Mongol invasion." },
            new() { Id = 31, Naziv = "Resident Evil 4", GodinaIzdavanja = 2005, Cena = 19.99m, IzdavacId = 9,
                Opis = "A government agent enters a remote European village full of hostile infected locals to rescue the president's daughter." },
            new() { Id = 32, Naziv = "Street Fighter 6", GodinaIzdavanja = 2023, Cena = 59.99m, IzdavacId = 9,
                Opis = "Martial artists from around the world meet in one-on-one duels with combos, special moves and online tournaments." },
            new() { Id = 33, Naziv = "Monster Hunter: World", GodinaIzdavanja = 2018, Cena = 29.99m, IzdavacId = 9,
                Opis = "Track enormous beasts through living ecosystems, slay them with friends and craft better armor from their remains." },
            new() { Id = 34, Naziv = "Devil May Cry 5", GodinaIzdavanja = 2019, Cena = 29.99m, IzdavacId = 9,
                Opis = "Stylish demon slayers juggle enemies with swords, pistols and a mechanical arm in spectacular combat." },
            new() { Id = 35, Naziv = "Final Fantasy VII Remake", GodinaIzdavanja = 2020, Cena = 69.99m, IzdavacId = 10,
                Opis = "A former soldier with a giant sword joins eco-terrorists who fight a company draining the life of the planet." },
            new() { Id = 36, Naziv = "Life Is Strange", GodinaIzdavanja = 2015, Cena = 19.99m, IzdavacId = 10,
                Opis = "A shy photography student discovers she can rewind time and changes the fate of her best friend and their small town." },
            new() { Id = 37, Naziv = "Tomb Raider", GodinaIzdavanja = 2013, Cena = 14.99m, IzdavacId = 10,
                Opis = "A young archaeologist is shipwrecked on a mysterious island and learns to survive against a violent cult." },
            new() { Id = 38, Naziv = "Halo: Combat Evolved", GodinaIzdavanja = 2001, Cena = 9.99m, IzdavacId = 11,
                Opis = "An armored super soldier crash-lands on a giant ring in space and uncovers its terrible purpose." },
            new() { Id = 39, Naziv = "Forza Horizon 5", GodinaIzdavanja = 2021, Cena = 59.99m, IzdavacId = 11,
                Opis = "Join a festival of fast cars and drive freely across the deserts, jungles and towns of Mexico." },
            new() { Id = 40, Naziv = "Age of Empires II: Definitive Edition", GodinaIzdavanja = 2019, Cena = 19.99m, IzdavacId = 11,
                Opis = "Gather resources, build a medieval town and command knights and archers against rival civilizations in real time." },
            new() { Id = 41, Naziv = "Microsoft Flight Simulator", GodinaIzdavanja = 2020, Cena = 59.99m, IzdavacId = 11,
                Opis = "Pilot detailed airplanes over the whole planet with live weather and real airports." },
            new() { Id = 42, Naziv = "Sea of Thieves", GodinaIzdavanja = 2018, Cena = 39.99m, IzdavacId = 11,
                Opis = "Sail a ship with friends, dig up buried treasure and battle other pirate crews on a shared ocean." },
            new() { Id = 43, Naziv = "Ori and the Will of the Wisps", GodinaIzdavanja = 2020, Cena = 29.99m, IzdavacId = 11,
                Opis = "A small glowing spirit leaps through a beautiful wounded forest to find a lost owl in an emotional tale." },
            new() { Id = 44, Naziv = "BioShock", GodinaIzdavanja = 2007, Cena = 19.99m, IzdavacId = 12,
                Opis = "A plane crash survivor explores a decaying underwater city where a utopian experiment and genetic mutation went wrong." },
            new() { Id = 45, Naziv = "Civilization VI", GodinaIzdavanja = 2016, Cena = 59.99m, IzdavacId = 12,
                Opis = "Guide a nation from the stone age to the space age, turn by turn, through science, culture, diplomacy and war." },
            new() { Id = 46, Naziv = "NBA 2K24", GodinaIzdavanja = 2023, Cena = 59.99m, IzdavacId = 12,
                Opis = "Dribble, dunk and shoot with professional basketball players or build your own career on the court." },
            new() { Id = 47, Naziv = "XCOM 2", GodinaIzdavanja = 2016, Cena = 49.99m, IzdavacId = 12,
                Opis = "Command a guerrilla squad in tense turn-based battles against alien rulers, where fallen soldiers never come back." },
            new() { Id = 48, Naziv = "Call of Duty 4: Modern Warfare", GodinaIzdavanja = 2007, Cena = 19.99m, IzdavacId = 13,
                Opis = "Elite British and American soldiers race to stop ultranationalists from launching nuclear missiles." },
            new() { Id = 49, Naziv = "Tony Hawk's Pro Skater 1 + 2", GodinaIzdavanja = 2020, Cena = 39.99m, IzdavacId = 13,
                Opis = "Chain flips, grinds and jumps on a skateboard through schools, warehouses and parks to a punk rock soundtrack." },
            new() { Id = 50, Naziv = "Sekiro: Shadows Die Twice", GodinaIzdavanja = 2019, Cena = 59.99m, IzdavacId = 13,
                Opis = "A one-armed shinobi seeks revenge and protects his young master through precise sword duels in feudal Japan." },
            new() { Id = 51, Naziv = "Overwatch", GodinaIzdavanja = 2016, Cena = 19.99m, IzdavacId = 14,
                Opis = "Two teams of colorful heroes with unique abilities clash over objectives in a bright near-future world." },
            new() { Id = 52, Naziv = "StarCraft II: Wings of Liberty", GodinaIzdavanja = 2010, Cena = 14.99m, IzdavacId = 14,
                Opis = "Humans, insect-like swarms and an advanced psychic race fight for control of the galaxy in fast base-building warfare." },
            new() { Id = 53, Naziv = "Diablo III", GodinaIzdavanja = 2012, Cena = 19.99m, IzdavacId = 14,
                Opis = "Slay hordes of demons in dark dungeons and collect ever more powerful loot." },
            new() { Id = 54, Naziv = "World of Warcraft", GodinaIzdavanja = 2004, Cena = 14.99m, IzdavacId = 14,
                Opis = "Thousands of players share a persistent fantasy world, form guilds and raid dungeons together online." },
            new() { Id = 55, Naziv = "Tekken 8", GodinaIzdavanja = 2024, Cena = 69.99m, IzdavacId = 15,
                Opis = "A bitter feud between father and son is settled with fists and kicks in a brutal three-dimensional tournament." },
            new() { Id = 56, Naziv = "Sonic Mania", GodinaIzdavanja = 2017, Cena = 19.99m, IzdavacId = 16,
                Opis = "A blue hedgehog dashes at supersonic speed through loops and springs in a tribute to the sixteen-bit era." },
            new() { Id = 57, Naziv = "Football Manager 2024", GodinaIzdavanja = 2023, Cena = 54.99m, IzdavacId = 16,
                Opis = "Take the role of a soccer coach who picks tactics, signs transfers and handles the press, without kicking the ball yourself." },
            new() { Id = 58, Naziv = "Total War: Warhammer III", GodinaIzdavanja = 2022, Cena = 59.99m, IzdavacId = 16,
                Opis = "Lead huge fantasy armies of ogres, demons and dwarfs through empire management and massive battles." },
            new() { Id = 59, Naziv = "Metal Gear Solid V: The Phantom Pain", GodinaIzdavanja = 2015, Cena = 19.99m, IzdavacId = 17,
                Opis = "A legendary mercenary wakes from a coma, builds a private army and infiltrates enemy bases unseen." },
            new() { Id = 60, Naziv = "Silent Hill 2", GodinaIzdavanja = 2001, Cena = 19.99m, IzdavacId = 17,
                Opis = "A grieving widower receives a letter from his dead wife and looks for her in a foggy town that reflects his guilt." },
            new() { Id = 61, Naziv = "Hotline Miami", GodinaIzdavanja = 2012, Cena = 9.99m, IzdavacId = 18,
                Opis = "A masked killer clears buildings of Russian mobsters in split-second violence with a pulsing eighties soundtrack." },
            new() { Id = 62, Naziv = "Cult of the Lamb", GodinaIzdavanja = 2022, Cena = 24.99m, IzdavacId = 18,
                Opis = "A cute possessed animal starts a religious community in the woods, cares for the followers and preaches to them." },
            new() { Id = 63, Naziv = "The Talos Principle", GodinaIzdavanja = 2014, Cena = 39.99m, IzdavacId = 18,
                Opis = "A robot solves logic challenges among ancient ruins and questions what it means to be conscious." },
            new() { Id = 64, Naziv = "Stray", GodinaIzdavanja = 2022, Cena = 29.99m, IzdavacId = 19,
                Opis = "A lost cat wanders the alleys of a walled neon city inhabited only by robots and looks for a way back outside." },
            new() { Id = 65, Naziv = "Outer Wilds", GodinaIzdavanja = 2019, Cena = 24.99m, IzdavacId = 19,
                Opis = "An astronaut explores a tiny solar system caught in a time loop that ends with the sun exploding every 22 minutes." },
            new() { Id = 66, Naziv = "Journey", GodinaIzdavanja = 2012, Cena = 14.99m, IzdavacId = 8,
                Opis = "A robed traveler crosses endless sand toward a distant mountain and meets silent strangers along the way." },
            new() { Id = 67, Naziv = "Overcooked! 2", GodinaIzdavanja = 2018, Cena = 24.99m, IzdavacId = 20,
                Opis = "Friends chop, cook and serve meals together in chaotic kitchens before the time runs out." },
            new() { Id = 68, Naziv = "Worms W.M.D", GodinaIzdavanja = 2016, Cena = 29.99m, IzdavacId = 20,
                Opis = "Squads of tiny cartoon creatures take turns blowing each other up with ridiculous weapons on destructible landscapes." },
            new() { Id = 69, Naziv = "Crusader Kings III", GodinaIzdavanja = 2020, Cena = 49.99m, IzdavacId = 21,
                Opis = "Rule a medieval dynasty through marriages, plots, betrayal and inheritance across many generations." },
            new() { Id = 70, Naziv = "Cities: Skylines", GodinaIzdavanja = 2015, Cena = 29.99m, IzdavacId = 21,
                Opis = "Design a modern city with roads, public transport, water and power, and keep the citizens happy." },
            new() { Id = 71, Naziv = "Stardew Valley", GodinaIzdavanja = 2016, Cena = 14.99m, IzdavacId = 22,
                Opis = "Leave an office job, restore your grandfather's old farm, grow crops and befriend the villagers." },
            new() { Id = 72, Naziv = "Hollow Knight", GodinaIzdavanja = 2017, Cena = 14.99m, IzdavacId = 23,
                Opis = "A tiny masked insect explores a vast ruined underground kingdom full of secrets and difficult enemies." },
            new() { Id = 73, Naziv = "Hades", GodinaIzdavanja = 2020, Cena = 24.99m, IzdavacId = 24,
                Opis = "The son of the god of the dead fights his way out of the underworld, dies and tries again with new divine gifts." },
            new() { Id = 74, Naziv = "Baldur's Gate 3", GodinaIzdavanja = 2023, Cena = 59.99m, IzdavacId = 25,
                Opis = "A party of adventurers infected with mind-controlling parasites makes choices and rolls dice in a rich fantasy story." },
            new() { Id = 75, Naziv = "Minecraft", GodinaIzdavanja = 2011, Cena = 26.99m, IzdavacId = 26,
                Opis = "Mine blocks, craft tools and build anything you can imagine in an endless world made of cubes." },
            new() { Id = 76, Naziv = "Terraria", GodinaIzdavanja = 2011, Cena = 9.99m, IzdavacId = 27,
                Opis = "Dig deep, collect ores, build houses and fight giant bosses in a two-dimensional pixel world." },
            new() { Id = 77, Naziv = "Frostpunk", GodinaIzdavanja = 2018, Cena = 29.99m, IzdavacId = 28,
                Opis = "Lead the last city on a frozen Earth, keep the generator burning and decide which laws are worth the lives they save." },
            new() { Id = 78, Naziv = "This War of Mine", GodinaIzdavanja = 2014, Cena = 19.99m, IzdavacId = 28,
                Opis = "Ordinary civilians hide in a besieged city and search for food and medicine at night, facing painful moral choices." },
            new() { Id = 79, Naziv = "Animal Crossing: New Horizons", GodinaIzdavanja = 2020, Cena = 59.99m, IzdavacId = 2,
                Opis = "Settle on a peaceful island, decorate your home, catch fish and chat with friendly animal neighbors at your own pace." },
            new() { Id = 80, Naziv = "Mario Kart 8 Deluxe", GodinaIzdavanja = 2017, Cena = 59.99m, IzdavacId = 2,
                Opis = "Famous cartoon characters speed around wild tracks and throw shells and bananas at each other, fun for the whole family." },
        ];

        public static readonly VideoIgraZanr[] VideoIgraZanrovi =
        [
            .. Veze(1, 1, 3, 2), // The Witcher 3: RPG, Adventure, Action
            .. Veze(2, 1, 2), // Cyberpunk 2077: RPG, Action
            .. Veze(3, 3, 2), // Zelda: Breath of the Wild: Adventure, Action
            .. Veze(4, 4, 3), // Super Mario Odyssey: Platformer, Adventure
            .. Veze(5, 5, 3), // Portal 2: Puzzle, Adventure
            .. Veze(6, 6, 2), // Half-Life 2: Shooter, Action
            .. Veze(7, 1, 2), // Elden Ring: RPG, Action
            .. Veze(8, 1, 2), // Dark Souls III: RPG, Action
            .. Veze(9, 2, 3), // Grand Theft Auto V: Action, Adventure
            .. Veze(10, 2, 3), // Red Dead Redemption 2: Action, Adventure
            .. Veze(11, 1, 3), // The Elder Scrolls V: Skyrim: RPG, Adventure
            .. Veze(12, 1, 6), // Fallout 4: RPG, Shooter
            .. Veze(13, 6, 2), // Doom Eternal: Shooter, Action
            .. Veze(14, 14, 2), // Dishonored 2: Stealth, Action
            .. Veze(15, 1, 6), // Mass Effect 2: RPG, Shooter
            .. Veze(16, 11, 6, 13), // Dead Space: Horror, Shooter, Survival
            .. Veze(17, 8, 16), // The Sims 4: Simulation, Sandbox
            .. Veze(18, 9, 8), // EA Sports FC 24: Sports, Simulation
            .. Veze(19, 10, 2), // Need for Speed: Most Wanted: Racing, Action
            .. Veze(20, 3, 4, 5), // It Takes Two: Adventure, Platformer, Puzzle
            .. Veze(21, 2, 14, 3), // Assassin's Creed II: Action, Stealth, Adventure
            .. Veze(22, 6, 3), // Far Cry 3: Shooter, Adventure
            .. Veze(23, 4), // Rayman Legends: Platformer
            .. Veze(24, 6, 7), // Rainbow Six Siege: Shooter, Strategy
            .. Veze(25, 2, 3), // God of War: Action, Adventure
            .. Veze(26, 3, 11, 13), // The Last of Us: Adventure, Horror, Survival
            .. Veze(27, 1, 2), // Horizon Zero Dawn: RPG, Action
            .. Veze(28, 10, 8), // Gran Turismo 7: Racing, Simulation
            .. Veze(29, 2, 3), // Marvel's Spider-Man: Action, Adventure
            .. Veze(30, 2, 14), // Ghost of Tsushima: Action, Stealth
            .. Veze(31, 11, 6), // Resident Evil 4: Horror, Shooter
            .. Veze(32, 12), // Street Fighter 6: Fighting
            .. Veze(33, 1, 2), // Monster Hunter: World: RPG, Action
            .. Veze(34, 2), // Devil May Cry 5: Action
            .. Veze(35, 1, 2), // Final Fantasy VII Remake: RPG, Action
            .. Veze(36, 3), // Life Is Strange: Adventure
            .. Veze(37, 3, 2, 13), // Tomb Raider: Adventure, Action, Survival
            .. Veze(38, 6, 2), // Halo: Combat Evolved: Shooter, Action
            .. Veze(39, 10), // Forza Horizon 5: Racing
            .. Veze(40, 7), // Age of Empires II: Definitive Edition: Strategy
            .. Veze(41, 8), // Microsoft Flight Simulator: Simulation
            .. Veze(42, 3, 2), // Sea of Thieves: Adventure, Action
            .. Veze(43, 4, 3), // Ori and the Will of the Wisps: Platformer, Adventure
            .. Veze(44, 6, 11), // BioShock: Shooter, Horror
            .. Veze(45, 7), // Civilization VI: Strategy
            .. Veze(46, 9, 8), // NBA 2K24: Sports, Simulation
            .. Veze(47, 7), // XCOM 2: Strategy
            .. Veze(48, 6), // Call of Duty 4: Modern Warfare: Shooter
            .. Veze(49, 9), // Tony Hawk's Pro Skater 1 + 2: Sports
            .. Veze(50, 2, 14), // Sekiro: Shadows Die Twice: Action, Stealth
            .. Veze(51, 6), // Overwatch: Shooter
            .. Veze(52, 7), // StarCraft II: Wings of Liberty: Strategy
            .. Veze(53, 1, 2), // Diablo III: RPG, Action
            .. Veze(54, 1, 3), // World of Warcraft: RPG, Adventure
            .. Veze(55, 12), // Tekken 8: Fighting
            .. Veze(56, 4), // Sonic Mania: Platformer
            .. Veze(57, 9, 8, 7), // Football Manager 2024: Sports, Simulation, Strategy
            .. Veze(58, 7), // Total War: Warhammer III: Strategy
            .. Veze(59, 14, 2), // Metal Gear Solid V: The Phantom Pain: Stealth, Action
            .. Veze(60, 11, 3), // Silent Hill 2: Horror, Adventure
            .. Veze(61, 2), // Hotline Miami: Action
            .. Veze(62, 15, 8, 2), // Cult of the Lamb: Roguelike, Simulation, Action
            .. Veze(63, 5), // The Talos Principle: Puzzle
            .. Veze(64, 3, 5), // Stray: Adventure, Puzzle
            .. Veze(65, 3, 5), // Outer Wilds: Adventure, Puzzle
            .. Veze(66, 3), // Journey: Adventure
            .. Veze(67, 8), // Overcooked! 2: Simulation
            .. Veze(68, 7, 2), // Worms W.M.D: Strategy, Action
            .. Veze(69, 7, 1), // Crusader Kings III: Strategy, RPG
            .. Veze(70, 8, 7), // Cities: Skylines: Simulation, Strategy
            .. Veze(71, 8, 1), // Stardew Valley: Simulation, RPG
            .. Veze(72, 4, 2, 3), // Hollow Knight: Platformer, Action, Adventure
            .. Veze(73, 15, 2), // Hades: Roguelike, Action
            .. Veze(74, 1, 7, 3), // Baldur's Gate 3: RPG, Strategy, Adventure
            .. Veze(75, 16, 13), // Minecraft: Sandbox, Survival
            .. Veze(76, 16, 3), // Terraria: Sandbox, Adventure
            .. Veze(77, 7, 13, 8), // Frostpunk: Strategy, Survival, Simulation
            .. Veze(78, 13, 7), // This War of Mine: Survival, Strategy
            .. Veze(79, 8, 16), // Animal Crossing: New Horizons: Simulation, Sandbox
            .. Veze(80, 10), // Mario Kart 8 Deluxe: Racing
        ];

        private static IEnumerable<VideoIgraZanr> Veze(int igraId, int primarniZanrId, params int[] ostaliZanrovi)
        {
            yield return new VideoIgraZanr { VideoIgraId = igraId, ZanrId = primarniZanrId, Primarni = true };

            foreach (var zanrId in ostaliZanrovi)
                yield return new VideoIgraZanr { VideoIgraId = igraId, ZanrId = zanrId, Primarni = false };
        }
    }
}