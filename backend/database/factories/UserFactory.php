<?php

namespace Database\Factories;

use Illuminate\Database\Eloquent\Factories\Factory;
use Illuminate\Support\Facades\Hash;

/**
 * @extends \Illuminate\Database\Eloquent\Factories\Factory<\App\Models\User>
 */
class UserFactory extends Factory
{
    protected static ?string $password;

    /**
     * Define the model's default state.
     *
     * @return array<string, mixed>
     */
    public function definition(): array
    {
        return [
            'name' => fake()->name(),
            'email' => fake()->unique()->safeEmail(),
            'password' => static::$password ??= Hash::make('password'),
            'driving_side' => fake()->randomElement(['left', 'right']),
            'country' => fake()->country(),
            'total_hours' => fake()->randomFloat(1, 0, 100),
            'lessons_completed' => fake()->numberBetween(0, 20),
            'best_score' => fake()->numberBetween(0, 100),
        ];
    }
}
