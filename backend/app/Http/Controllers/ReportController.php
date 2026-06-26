<?php

namespace App\Http\Controllers;

use App\Models\Report;
use App\Models\DrivingSession;
use Illuminate\Http\Request;

class ReportController extends Controller
{
    /**
     * Display the specified report.
     */
    public function show(Request $request, $id)
    {
        $report = Report::where('id', $id)
            ->whereHas('session', function ($query) use ($request) {
                $query->where('user_id', $request->user()->id);
            })
            ->with('session.drivingEvents')
            ->firstOrFail();

        return response()->json($report);
    }

    /**
     * Display a listing of user's reports.
     */
    public function index(Request $request)
    {
        $reports = Report::where('user_id', $request->user()->id)
            ->with('session.lesson')
            ->orderBy('created_at', 'desc')
            ->paginate(20);

        return response()->json($reports);
    }
}
