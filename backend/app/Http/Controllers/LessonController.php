<?php

namespace App\Http\Controllers;

use App\Models\Lesson;
use Illuminate\Http\Request;

class LessonController extends Controller
{
    /**
     * Display a listing of lessons.
     */
    public function index(Request $request)
    {
        $lessons = Lesson::where('is_active', true)
            ->orderBy('unlock_order')
            ->get();

        return response()->json($lessons);
    }

    /**
     * Display the specified lesson.
     */
    public function show($id)
    {
        $lesson = Lesson::findOrFail($id);

        return response()->json($lesson);
    }
}
