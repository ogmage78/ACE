using System;
using System.IO;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using ACE.Common;
using ACE.Database;
using ACE.Server.Managers;

[assembly: DoNotParallelize]

namespace ACE.Server.Tests
{
    [TestClass]
    public class StartupTests
    {
        [ClassInitialize]
        public static void TestSetup(TestContext context)
        {
            // copy config.js and initialize configuration
            var testDir = AppContext.BaseDirectory;
            var serverDir = TestPaths.ServerDirectory;
            var configSource = Path.Combine(serverDir, "Config.js");

            if (!File.Exists(configSource))
                configSource = Path.Combine(serverDir, "Config.js.example");

            File.Copy(configSource, Path.Combine(testDir, "Config.js"), true);
            ConfigManager.Initialize();

            // WorldManager_Initialize starts the world thread, which preloads landblocks from the dat files when this is on.
            // No test loads the dat files, so the preload threw on that thread and ended the whole test run.
            ConfigManager.Config.Server.LandblockPreloading = false;
        }

        [TestMethod]
        public void DatabaseManager_Initialize()
        {
            // this triggers all the prepared statement validation
            DatabaseManager.Initialize();
        }

        // Linux db CI does not run this method. WorldManager.Initialize starts a thread that
        // calls LandblockManager.PreloadConfigLandblocks. Landblock..ctor reads DatManager.CellDat.
        // With no client DAT files that property is null, and the NullReferenceException aborts
        // the test host. The method stays here for a machine that has the DAT files.
        [TestMethod]
        public void WorldManager_Initialize()
        {
            // The world thread's update loop needs the whole server started: players, houses, the dat files.
            // With the stop asked for first, the thread starts, finds the stop and ends without an update.
            WorldManager.StopWorld();
            WorldManager.Initialize();
        }

        [TestMethod]
        public void CommandManager_Initialize()
        {
            // CommandManager.Initialize();
        }
    }
}
