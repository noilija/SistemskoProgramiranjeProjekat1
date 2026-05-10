using SysProj1;

Server.FolderPath = "D:\\Ilija\\Faks\\uni\\III_GOD\\VI\\SysProg\\proj\\SysProj1\\fajlovi\\";

HashCache.HashDuration = 30; // u sekundama
HashCache.TimerDuration = 30000; // u milisekundama (ovo je minut)


// 1 pokretanje servera
new Thread(() => Server.pokreniServer()).Start();

// cekamo sekundu da se podigne server
Thread.Sleep(1000);

// 2 pokrecemo stresore
for (int i = 0; i < 10; i++)
{
    new Thread(() => StresSistem.stresor()).Start();
}


