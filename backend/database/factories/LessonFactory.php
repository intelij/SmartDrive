<?php

namespace Database\Factories;

use Illuminate\Database\Eloquent\Factories\Factory;

/**
 * @extends \Illuminate\Database\Eloquent\Factories\Factory<\App\Models\Lesson>
 */
class LessonFactory extends Factory
{
    /**
     * Define the model's default state.
     *
     * @return array<string, mixed>
     */
    public function definition(): array
    {
        return [
            'title' => fake()->sentence(3),
            'description' => fake()->paragraph(),
            'objectives' => [
                ['description' => fake()->sentence(), 'is_required' => true],
                ['description' => fake()->sentence(), 'is_required' => false],
            ],
            'pass_score' => 80,
            'time_limit' => fake()->numberBetween(300, 900),
            'unlock_order' => fake()->numberBetween(1, 10),
            'is_active' => true,
        ];
    }
}
