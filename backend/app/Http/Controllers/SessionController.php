<?php

namespace App\Http\Controllers;

use App\Models\DrivingSession;
use App\Models\Lesson;
use Illuminate\Http\Request;

class SessionController extends Controller
{
    /**
     * Start a new driving session.
     */
    public function start(Request $request)
    {
        $request->validate([
            'lesson_id' => 'nullable|exists:lessons,id',
            'mode' => 'required|in:practice,test,lesson',
            'weather' => 'nullable|string',
        ]);

        $session = DrivingSession::create([
            'user_id' => $request->user()->id,
            'lesson_id' => $request->lesson_id,
            'mode' => $request->mode,
            'started_at' => now(),
            'weather' => $request->weather ?? 'clear',
            'is_completed' => false,
        ]);

        return response()->json($session, 201);
    }

    /**
     * End a driving session.
     */
    public function end(Request $request)
    {
        $request->validate([
            'session_id' => 'required|exists:driving_sessions,id',
        ]);

        $session = DrivingSession::findOrFail($request->session_id);
        
        // Verify ownership
        if ($session->user_id !== $request->user()->id) {
            return response()->json(['error' => 'Unauthorized'], 403);
        }

        $session->update([
            'ended_at' => now(),
            'duration' => now()->diffInSeconds($session->started_at),
            'is_completed' => true,
        ]);

        // Update user statistics
        $user = $request->user();
        $user->total_hours += $session->duration / 3600;
        if ($session->mode === 'lesson') {
            $user->lessons_completed += 1;
        }
        $user->save();

        return response()->json($session);
    }

    /**
     * Display the specified session.
     */
    public function show(Request $request, $id)
    {
        $session = DrivingSession::with(['drivingEvents', 'score', 'report'])
            ->where('id', $id)
            ->where('user_id', $request->user()->id)
            ->firstOrFail();

        return response()->json($session);
    }

    /**
     * Display a listing of user's sessions.
     */
    public function index(Request $request)
    {
        $sessions = DrivingSession::where('user_id', $request->user()->id)
            ->with(['lesson', 'score'])
            ->orderBy('created_at', 'desc')
            ->paginate(20);

        return response()->json($sessions);
    }
}
