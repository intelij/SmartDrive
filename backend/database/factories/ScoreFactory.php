<?php

namespace Database\Factories;

use Illuminate\Database\Eloquent\Factories\Factory;

/**
 * @extends \Illuminate\Database\Eloquent\Factories\Factory<\App\Models\Score>
 */
class ScoreFactory extends Factory
{
    /**
     * Define the model's default state.
     *
     * @return array<string, mixed>
     */
    public function definition(): array
    {
        $finalScore = fake()->numberBetween(0, 100);
        
        return [
            'user_id' => \App\Models\User::factory(),
            'session_id' => \App\Models\DrivingSession::factory(),
            'final_score' => $finalScore,
            'has_passed' => $finalScore >= 80,
            'has_failed' => $finalScore < 50,
            'pass_mark' => 80,
        ];
    }
}
