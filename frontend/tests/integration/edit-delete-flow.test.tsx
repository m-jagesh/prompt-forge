import { describe, it, expect, beforeEach } from 'vitest';
import { http, HttpResponse } from 'msw';
import { server } from '../../src/tests/mocks/server';
import type { PromptDetailResponse, PaginatedResponse, PromptWithComments } from '../../src/services/api/types';

const API_URL = 'http://localhost:5118/api/v2';

describe('Edit and Delete Flow - Metadata Integration Tests', () => {
  let mockPrompt: PromptDetailResponse;
  let mockPromptList: PromptWithComments[];

  beforeEach(() => {
    mockPrompt = {
      id: '999',
      title: 'Original Title',
      description: 'Original description',
      promptText: 'Original prompt text',
      targetModels: ['GPT-4'],
      languages: ['Python'],
      promptType: 'Coding',
      useCaseTags: ['Testing', 'QA'],
      upvotes: 10,
      downvotes: 1,
      viewCount: 50,
      averageRating: 4.2,
      ratingCount: 5,
      copyCount: 8,
      authorSessionId: 'test-session',
      createdAt: '2025-10-27T10:00:00Z',
      updatedAt: '2025-10-27T10:00:00Z',
    };

    mockPromptList = [
      {
        id: '999',
        title: 'Original Title',
        description: 'Original description',
        targetModels: ['GPT-4'],
        languages: ['Python'],
        promptType: 'Coding',
        useCaseTags: ['Testing', 'QA'],
        upvotes: 10,
        downvotes: 1,
        viewCount: 50,
        averageRating: 4.2,
        ratingCount: 5,
        createdAt: '2025-10-27T10:00:00Z',
        updatedAt: '2025-10-27T10:00:00Z',
        commentCount: 0,
      },
    ];
  });

  it('T095: verifies metadata in update request and list response', async () => {
    let updateRequestBody: any = null;
    let savedPrompt: PromptDetailResponse | null = null;

    server.use(
      http.get(\`\${API_URL}/prompts/999\`, () => {
        return HttpResponse.json(savedPrompt || mockPrompt);
      }),

      http.put(\`\${API_URL}/prompts/999\`, async ({ request }) => {
        const body = await request.json() as any;
        updateRequestBody = body;
        
        savedPrompt = {
          ...mockPrompt,
          title: body.title,
          description: body.description,
          promptText: body.promptText,
          targetModels: body.targetModels || [],
          languages: body.languages || [],
          promptType: body.promptType || undefined,
          useCaseTags: body.useCaseTags || [],
          updatedAt: new Date().toISOString(),
        };

        mockPromptList[0] = {
          ...mockPromptList[0],
          title: savedPrompt.title,
          description: savedPrompt.description,
          targetModels: savedPrompt.targetModels,
          languages: savedPrompt.languages,
          promptType: savedPrompt.promptType,
          useCaseTags: savedPrompt.useCaseTags,
          updatedAt: savedPrompt.updatedAt,
        };

        return HttpResponse.json(savedPrompt);
      }),

      http.get(\`\${API_URL}/prompts\`, () => {
        const response: PaginatedResponse<PromptWithComments> = {
          data: mockPromptList,
          meta: {
            cursor: mockPromptList[0]?.id || null,
            pageSize: 10,
            hasMore: false,
            totalCount: mockPromptList.length,
          },
        };
        return HttpResponse.json(response);
      })
    );

    const { default: promptsApi } = await import('../../src/services/api/prompts');

    const originalPrompt = await promptsApi.getById('999');
    expect(originalPrompt.promptType).toBe('Coding');

    await promptsApi.update('999', {
      title: 'Updated Title',
      description: originalPrompt.description,
      promptText: originalPrompt.promptText,
      promptType: 'Debugging',
      targetModels: ['GPT-4', 'Claude 3 Opus'],
      languages: ['Python', 'JavaScript'],
      useCaseTags: originalPrompt.useCaseTags,
    });

    expect(updateRequestBody.promptType).toBe('Debugging');
    expect(updateRequestBody.targetModels).toContain('Claude 3 Opus');

    const promptsList = await promptsApi.getAll({ page: 1, pageSize: 10 });
    const updated = promptsList.data.find(p => p.id === '999');
    
    expect(updated?.promptType).toBe('Debugging');
    expect(updated?.targetModels).toEqual(['GPT-4', 'Claude 3 Opus']);
  });
});
