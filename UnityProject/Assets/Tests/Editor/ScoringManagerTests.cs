using NUnit.Framework;
using UnityEngine;
using DriveSmart.Scoring;

namespace DriveSmart.Tests
{
    public class ScoringManagerTests
    {
        private ScoringManager scoringManager;
        private GameObject testGameObject;

        [SetUp]
        public void SetUp()
        {
            testGameObject = new GameObject("ScoringManager");
            scoringManager = testGameObject.AddComponent<ScoringManager>();
        }

        [TearDown]
        public void TearDown()
        {
            if (testGameObject != null)
            {
                Object.DestroyImmediate(testGameObject);
            }
        }

        [Test]
        public void ResetScore_SetsScoreToStartingValue()
        {
            // Arrange
            scoringManager.ResetScore();
            
            // Act
            int initialScore = scoringManager.CurrentScore;
            
            // Assert
            Assert.AreEqual(100, initialScore, "Score should start at 100");
        }

        [Test]
        public void OnRoadSignDetected_IncreasesScore()
        {
            // Arrange
            scoringManager.ResetScore();
            RoadSign testSign = CreateTestRoadSign(5, 0);
            int initialScore = scoringManager.CurrentScore;
            
            // Act
            scoringManager.OnRoadSignDetected(testSign);
            
            // Assert
            Assert.AreEqual(initialScore + 5, scoringManager.CurrentScore, "Score should increase by sign reward");
        }

        [Test]
        public void OnRoadSignViolated_DecreasesScore()
        {
            // Arrange
            scoringManager.ResetScore();
            RoadSign testSign = CreateTestRoadSign(0, 20);
            int initialScore = scoringManager.CurrentScore;
            
            // Act
            scoringManager.OnRoadSignViolated(testSign);
            
            // Assert
            Assert.AreEqual(initialScore - 20, scoringManager.CurrentScore, "Score should decrease by penalty");
        }

        [Test]
        public void OnSpeedViolation_DecreasesScoreBasedOnSeverity()
        {
            // Arrange
            scoringManager.ResetScore();
            int initialScore = scoringManager.CurrentScore;
            
            // Act
            scoringManager.OnSpeedViolation(70f, 60f); // 10 over limit
            
            // Assert
            Assert.Less(scoringManager.CurrentScore, initialScore, "Score should decrease on speed violation");
        }

        [Test]
        public void OnCollision_DecreasesScoreSignificantly()
        {
            // Arrange
            scoringManager.ResetScore();
            int initialScore = scoringManager.CurrentScore;
            
            // Act
            scoringManager.OnCollision(new Collision());
            
            // Assert
            Assert.AreEqual(initialScore - 50, scoringManager.CurrentScore, "Score should decrease by collision penalty");
        }

        [Test]
        public void OnCorrectStop_IncreasesScore()
        {
            // Arrange
            scoringManager.ResetScore();
            int initialScore = scoringManager.CurrentScore;
            
            // Act
            scoringManager.OnCorrectStop();
            
            // Assert
            Assert.AreEqual(initialScore + 5, scoringManager.CurrentScore, "Score should increase for correct stop");
        }

        [Test]
        public void OnIndicatorUsed_IncreasesScore()
        {
            // Arrange
            scoringManager.ResetScore();
            int initialScore = scoringManager.CurrentScore;
            
            // Act
            scoringManager.OnIndicatorUsed();
            
            // Assert
            Assert.AreEqual(initialScore + 3, scoringManager.CurrentScore, "Score should increase for indicator use");
        }

        [Test]
        public void Score_ClampedBetweenZeroAndOneHundred()
        {
            // Arrange
            scoringManager.ResetScore();
            
            // Act - Try to exceed 100
            for (int i = 0; i < 20; i++)
            {
                scoringManager.OnCorrectStop();
            }
            
            // Assert
            Assert.LessOrEqual(100, scoringManager.CurrentScore, "Score should not exceed 100");
            
            // Act - Try to go below 0
            for (int i = 0; i < 30; i++)
            {
                scoringManager.OnCollision(new Collision());
            }
            
            // Assert
            Assert.GreaterOrEqual(0, scoringManager.CurrentScore, "Score should not go below 0");
        }

        [Test]
        public void HasPassed_ReturnsTrueWhenScoreAbovePassMark()
        {
            // Arrange
            scoringManager.ResetScore();
            
            // Act
            for (int i = 0; i < 5; i++)
            {
                scoringManager.OnCorrectStop();
            }
            
            // Assert
            Assert.IsTrue(scoringManager.HasPassed, "Should pass when score >= 80");
        }

        [Test]
        public void TestMode_CausesAutoFailOnCollision()
        {
            // Arrange
            scoringManager.SetTestMode(true);
            scoringManager.ResetScore();
            
            // Act
            scoringManager.OnCollision(new Collision());
            
            // Assert
            Assert.IsTrue(scoringManager.HasFailed, "Should auto-fail on collision in test mode");
        }

        [Test]
        public void GenerateReport_ReturnsValidReport()
        {
            // Arrange
            scoringManager.ResetScore();
            scoringManager.OnCorrectStop();
            scoringManager.OnIndicatorUsed();
            
            // Act
            DrivingReport report = scoringManager.GenerateReport();
            
            // Assert
            Assert.IsNotNull(report, "Report should not be null");
            Assert.AreEqual(108, report.finalScore, "Report should have correct final score");
            Assert.IsNotNull(report.events, "Report should have events");
            Assert.Greater(report.events.Count, 0, "Report should have at least one event");
        }

        private RoadSign CreateTestRoadSign(int reward, int penalty)
        {
            GameObject signObject = new GameObject("TestSign");
            RoadSign sign = signObject.AddComponent<RoadSign>();
            // Use reflection or a test helper to set private fields
            return sign;
        }
    }
}
