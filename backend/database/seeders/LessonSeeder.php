<?php

namespace Database\Seeders;

use Illuminate\Database\Seeder;
use App\Models\Lesson;

class LessonSeeder extends Seeder
{
    /**
     * Run the database seeds.
     */
    public function run(): void
    {
        $lessons = [
            [
                'title' => 'Vehicle Controls',
                'description' => 'Learn basic vehicle controls including starting, moving, braking, and steering.',
                'objectives' => [
                    ['description' => 'Start the vehicle', 'is_required' => true],
                    ['description' => 'Move forward', 'is_required' => true],
                    ['description' => 'Apply brakes', 'is_required' => true],
                    ['description' => 'Reverse', 'is_required' => true],
                    ['description' => 'Turn left and right', 'is_required' => true],
                ],
                'pass_score' => 80,
                'time_limit' => 300,
                'unlock_order' => 1,
                'is_active' => true,
            ],
            [
                'title' => 'Residential Driving',
                'description' => 'Drive in a residential area while observing road signs and maintaining safe speeds.',
                'objectives' => [
                    ['description' => 'Observe road signs', 'is_required' => true],
                    ['description' => 'Stop correctly at stop signs', 'is_required' => true],
                    ['description' => 'Maintain speed limit', 'is_required' => true],
                    ['description' => 'Avoid collisions', 'is_required' => true],
                ],
                'pass_score' => 80,
                'time_limit' => 600,
                'unlock_order' => 2,
                'is_active' => true,
            ],
            [
                'title' => 'City Driving',
                'description' => 'Navigate city traffic with traffic lights, pedestrians, and complex intersections.',
                'objectives' => [
                    ['description' => 'Obey traffic lights', 'is_required' => true],
                    ['description' => 'Yield to pedestrians', 'is_required' => true],
                    ['description' => 'Navigate intersections', 'is_required' => true],
                    ['description' => 'Park correctly', 'is_required' => false],
                ],
                'pass_score' => 80,
                'time_limit' => 900,
                'unlock_order' => 3,
                'is_active' => true,
            ],
        ];

        foreach ($lessons as $lesson) {
            Lesson::create($lesson);
        }
    }
}
