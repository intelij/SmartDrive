<?php

namespace Tests\Unit;

use Tests\TestCase;
use App\Models\Lesson;
use Illuminate\Foundation\Testing\RefreshDatabase;

class LessonTest extends TestCase
{
    use RefreshDatabase;

    public function test_lesson_creation()
    {
        $lesson = Lesson::create([
            'title' => 'Test Lesson',
            'description' => 'A test lesson description',
            'objectives' => [
                ['description' => 'Objective 1', 'is_required' => true],
                ['description' => 'Objective 2', 'is_required' => false],
            ],
            'pass_score' => 80,
            'time_limit' => 600,
            'unlock_order' => 1,
            'is_active' => true,
        ]);

        $this->assertDatabaseHas('lessons', [
            'title' => 'Test Lesson',
            'unlock_order' => 1,
        ]);
    }

    public function test_lesson_objectives_json_storage()
    {
        $objectives = [
            ['description' => 'Start vehicle', 'is_required' => true],
            ['description' => 'Move forward', 'is_required' => true],
        ];

        $lesson = Lesson::factory()->create([
            'objectives' => $objectives,
        ]);

        $this->assertEquals($objectives, $lesson->objectives);
        $this->assertIsArray($lesson->objectives);
    }

    public function test_lesson_pass_score_validation()
    {
        $lesson = Lesson::factory()->create([
            'pass_score' => 80,
        ]);

        $this->assertEquals(80, $lesson->pass_score);
        $this->assertGreaterThanOrEqual(0, $lesson->pass_score);
        $this->assertLessThanOrEqual(100, $lesson->pass_score);
    }

    public function test_active_lessons_scope()
    {
        Lesson::factory()->create(['is_active' => true]);
        Lesson::factory()->create(['is_active' => false]);
        Lesson::factory()->create(['is_active' => true]);

        $activeLessons = Lesson::where('is_active', true)->get();

        $this->assertCount(2, $activeLessons);
    }

    public function test_lesson_unlock_order()
    {
        Lesson::factory()->create(['unlock_order' => 1]);
        Lesson::factory()->create(['unlock_order' => 2]);
        Lesson::factory()->create(['unlock_order' => 3]);

        $orderedLessons = Lesson::orderBy('unlock_order')->get();

        $this->assertEquals(1, $orderedLessons[0]->unlock_order);
        $this->assertEquals(2, $orderedLessons[1]->unlock_order);
        $this->assertEquals(3, $orderedLessons[2]->unlock_order);
    }
}
