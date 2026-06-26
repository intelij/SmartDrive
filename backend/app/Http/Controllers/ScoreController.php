<?php

namespace App\Http\Controllers;

use App\Models\Score;
use App\Models\DrivingSession;
use Illuminate\Http\Request;

class ScoreController extends Controller
{
    /**
     * Store a new score.
     */
    public function store(Request $request)
    {
        $request->validate([
            'session_id' => 'required|exists:driving_sessions,id',
            'final_score' => 'required|integer|min:0|max:100',
            'has_passed' => 'required|boolean',
            'has_failed' => 'required|boolean',
            'pass_mark' => 'required|integer|min:0|max:100',
        ]);

        $session = DrivingSession::findOrFail($request->session_id);
        
        // Verify ownership
        if ($session->user_id !== $request->user()->id) {
            return response()->json(['error' => 'Unauthorized'], 403);
        }

        $score = Score::create([
            'user_id' => $request->user()->id,
            'session_id' => $request->session_id,
            'final_score' => $request->final_score,
            'has_passed' => $request->has_passed,
            'has_failed' => $request->has_failed,
            'pass_mark' => $request->pass_mark,
        ]);

        // Update user's best score
        $user = $request->user();
        if ($score->final_score > $user->best_score) {
            $user->best_score = $score->final_score;
            $user->save();
        }

        return response()->json($score, 201);
    }

    /**
     * Display the score for a session.
     */
    public function show(Request $request, $sessionId)
    {
        $score = Score::where('session_id', $sessionId)
            ->whereHas('session', function ($query) use ($request) {
                $query->where('user_id', $request->user()->id);
            })
            ->firstOrFail();

        return response()->json($score);
    }
}
