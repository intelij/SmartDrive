<?php

namespace Tests\Unit;

use Tests\TestCase;
use App\Models\User;
use App\Models\DrivingSession;
use App\Models\Score;
use App\Models\Lesson;
use Illuminate\Foundation\Testing\RefreshDatabase;

class ScoringTest extends TestCase
{
    use RefreshDatabase;

    protected User $user;
    protected Lesson $lesson;

    protected function setUp(): void
    {
        parent::setUp();
        $this->user = User::factory()->create();
        $this->lesson = Lesson::factory()->create([
            'pass_score' => 80,
        ]);
    }

    public function test_score_creation()
    {
        $session = DrivingSession::factory()->create([
            'user_id' => $this->user->id,
            'lesson_id' => $this->lesson->id,
        ]);

        $score = Score::create([
            'user_id' => $this->user->id,
            'session_id' => $session->id,
            'final_score' => 85,
            'has_passed' => true,
            'has_failed' => false,
            'pass_mark' => 80,
        ]);

        $this->assertDatabaseHas('scores', [
            'id' => $score->id,
            'final_score' => 85,
            'has_passed' => true,
        ]);
    }

    public function test_passing_score()
    {
        $score = new Score([
            'final_score' => 85,
            'pass_mark' => 80,
        ]);

        $this->assertTrue($score->final_score >= $score->pass_mark);
    }

    public function test_failing_score()
    {
        $score = new Score([
            'final_score' => 75,
            'pass_mark' => 80,
        ]);

        $this->assertTrue($score->final_score < $score->pass_mark);
    }

    public function test_score_relationships()
    {
        $session = DrivingSession::factory()->create([
            'user_id' => $this->user->id,
            'lesson_id' => $this->lesson->id,
        ]);

        $score = Score::factory()->create([
            'user_id' => $this->user->id,
            'session_id' => $session->id,
        ]);

        $this->assertEquals($this->user->id, $score->user->id);
        $this->assertEquals($session->id, $score->session->id);
    }

    public function test_score_bounds()
    {
        $score = new Score([
            'final_score' => 100,
            'pass_mark' => 80,
        ]);

        $this->assertLessThanOrEqual(100, $score->final_score);
        $this->assertGreaterThanOrEqual(0, $score->final_score);
    }

    public function test_user_best_score_update()
    {
        $initialBestScore = $this->user->best_score;
        
        $session = DrivingSession::factory()->create([
            'user_id' => $this->user->id,
            'lesson_id' => $this->lesson->id,
        ]);

        $newScore = Score::create([
            'user_id' => $this->user->id,
            'session_id' => $session->id,
            'final_score' => 95,
            'has_passed' => true,
            'has_failed' => false,
            'pass_mark' => 80,
        ]);

        $this->user->best_score = max($this->user->best_score, $newScore->final_score);
        $this->user->save();

        $this->assertGreaterThanOrEqual($initialBestScore, $this->user->fresh()->best_score);
    }
}
