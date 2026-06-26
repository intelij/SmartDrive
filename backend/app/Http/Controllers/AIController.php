<?php

namespace App\Http\Controllers;

use Illuminate\Http\Request;
use Illuminate\Support\Facades\Log;
use OpenAI\Client;

class AIController extends Controller
{
    protected $openai;

    public function __construct()
    {
        $apiKey = config('openai.api_key');
        if ($apiKey) {
            $this->openai = Client::factory()
                ->withApiKey($apiKey)
                ->withOrganization(config('openai.organization'))
                ->make();
        }
    }

    /**
     * Provide AI explanation for driving events.
     */
    public function explain(Request $request)
    {
        $request->validate([
            'events' => 'required|array',
            'events.*.type' => 'required|string',
            'events.*.description' => 'required|string',
            'score' => 'required|integer',
        ]);

        if (!$this->openai) {
            return response()->json([
                'error' => 'OpenAI API not configured',
                'explanation' => 'AI feedback is not available. Please configure the OpenAI API key.'
            ], 503);
        }

        $prompt = $this->buildExplanationPrompt($request->events, $request->score);

        try {
            $response = $this->openai->chat()->create([
                'model' => config('openai.model', 'gpt-4'),
                'messages' => [
                    [
                        'role' => 'system',
                        'content' => 'You are a driving instructor for an educational driving simulator. Provide clear, constructive feedback about driving performance. Be encouraging but honest about mistakes.'
                    ],
                    [
                        'role' => 'user',
                        'content' => $prompt
                    ]
                ],
                'max_tokens' => 500,
                'temperature' => 0.7,
            ]);

            $explanation = $response->choices[0]->message->content;

            return response()->json([
                'explanation' => $explanation
            ]);

        } catch (\Exception $e) {
            Log::error('OpenAI API error: ' . $e->getMessage());
            return response()->json([
                'error' => 'Failed to generate AI explanation',
                'explanation' => 'Unable to generate AI feedback at this time. Please try again later.'
            ], 500);
        }
    }

    /**
     * Provide detailed AI feedback for a session.
     */
    public function feedback(Request $request)
    {
        $request->validate([
            'session_id' => 'required|exists:driving_sessions,id',
        ]);

        if (!$this->openai) {
            return response()->json([
                'error' => 'OpenAI API not configured',
                'feedback' => 'AI feedback is not available. Please configure the OpenAI API key.'
            ], 503);
        }

        // Load session with events
        $session = DrivingSession::with(['drivingEvents', 'score', 'lesson'])
            ->where('id', $request->session_id)
            ->where('user_id', $request->user()->id)
            ->firstOrFail();

        $prompt = $this->buildFeedbackPrompt($session);

        try {
            $response = $this->openai->chat()->create([
                'model' => config('openai.model', 'gpt-4'),
                'messages' => [
                    [
                        'role' => 'system',
                        'content' => 'You are a professional driving instructor. Analyze the driving session and provide detailed feedback including strengths, areas for improvement, and specific recommendations.'
                    ],
                    [
                        'role' => 'user',
                        'content' => $prompt
                    ]
                ],
                'max_tokens' => 1000,
                'temperature' => 0.7,
            ]);

            $feedback = $response->choices[0]->message->content;

            // Save feedback to report
            $report = $session->report;
            if ($report) {
                $report->update(['ai_feedback' => $feedback]);
            }

            return response()->json([
                'feedback' => $feedback
            ]);

        } catch (\Exception $e) {
            Log::error('OpenAI API error: ' . $e->getMessage());
            return response()->json([
                'error' => 'Failed to generate AI feedback',
                'feedback' => 'Unable to generate AI feedback at this time. Please try again later.'
            ], 500);
        }
    }

    private function buildExplanationPrompt($events, $score)
    {
        $eventsText = implode("\n", array_map(function($event) {
            return "- {$event['type']}: {$event['description']}";
        }, $events));

        return "A student completed a driving session with the following events:\n\n{$eventsText}\n\nFinal score: {$score}/100\n\nProvide a brief explanation of why they received this score and what they can improve.";
    }

    private function buildFeedbackPrompt($session)
    {
        $eventsText = implode("\n", $session->drivingEvents->map(function($event) {
            return "- [{$event->timestamp}s] {$event->event_type}: {$event->description} (Score: {$event->score_change})";
        })->toArray());

        $scoreInfo = $session->score ? 
            "Final Score: {$session->score->final_score}/100, Passed: {$session->score->has_passed}" : 
            "No score recorded";

        $lessonInfo = $session->lesson ? 
            "Lesson: {$session->lesson->title}" : 
            "Mode: {$session->mode}";

        return "Driving Session Analysis:\n\n{$lessonInfo}\n{$scoreInfo}\n\nEvents:\n{$eventsText}\n\nProvide comprehensive feedback on this driving session.";
    }
}
