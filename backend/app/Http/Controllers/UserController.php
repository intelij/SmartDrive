<?php

namespace App\Http\Controllers;

use App\Models\User;
use Illuminate\Http\Request;

class UserController extends Controller
{
    /**
     * Get user profile.
     */
    public function profile(Request $request)
    {
        return response()->json($request->user());
    }

    /**
     * Update user profile.
     */
    public function updateProfile(Request $request)
    {
        $request->validate([
            'name' => 'sometimes|required|string|max:255',
            'driving_side' => 'sometimes|required|in:left,right',
            'country' => 'sometimes|required|string|max:100',
        ]);

        $user = $request->user();

        if ($request->has('name')) {
            $user->name = $request->name;
        }
        if ($request->has('driving_side')) {
            $user->driving_side = $request->driving_side;
        }
        if ($request->has('country')) {
            $user->country = $request->country;
        }

        $user->save();

        return response()->json($user);
    }

    /**
     * Get user statistics.
     */
    public function statistics(Request $request)
    {
        $user = $request->user();

        $stats = [
            'total_hours' => $user->total_hours,
            'lessons_completed' => $user->lessons_completed,
            'best_score' => $user->best_score,
            'total_sessions' => $user->drivingSessions()->count(),
            'passed_sessions' => $user->scores()->where('has_passed', true)->count(),
            'average_score' => $user->scores()->avg('final_score') ?? 0,
        ];

        return response()->json($stats);
    }
}
