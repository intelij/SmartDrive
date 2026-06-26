<?php

namespace Database\Factories;

use Illuminate\Database\Eloquent\Factories\Factory;

/**
 * @extends \Illuminate\Database\Eloquent\Factories\Factory<\App\Models\DrivingSession>
 */
class DrivingSessionFactory extends Factory
{
    /**
     * Define the model's default state.
     *
     * @return array<string, mixed>
     */
    public function definition(): array
    {
        return [
            'user_id' => \App\Models\User::factory(),
            'lesson_id' => \App\Models\Lesson::factory(),
            'mode' => fake()->randomElement(['practice', 'test', 'lesson']),
            'started_at' => fake()->dateTimeBetween('-1 month', 'now'),
            'ended_at' => fake()->dateTimeBetween('-1 month', 'now'),
            'duration' => fake()->randomFloat(2, 5, 60),
            'is_completed' => fake()->boolean(80),
            'weather' => fake()->randomElement(['clear', 'rain', 'cloudy', 'fog']),
        ];
    }
}
