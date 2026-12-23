import { describe, it, expect, beforeEach, vi } from 'vitest';
import { RollService } from './roll.service'
import { HttpClient, HttpParams } from '@angular/common/http';
import { firstValueFrom, of } from 'rxjs';
import '@angular/compiler';
import { TestBed } from '@angular/core/testing';
import { RollGenViewModel } from '../models/rollgen-view-model.model';
import { TestHelper } from '../../test-helper';

describe('Roll Service', () => {
    describe('unit', () => {
        let rollService: RollService;
        let httpClientSpy: { get: ReturnType<typeof vi.fn> };
    
        beforeEach(() => {
            httpClientSpy = { get: vi.fn() };
    
            rollService = new RollService(httpClientSpy as unknown as HttpClient);
        });

        it('gets the roll view model', async () => {
            let model = new RollGenViewModel(9266, 90210, 42, 600);
            httpClientSpy.get.mockReturnValue(of(model));

            const response = rollService.getViewModel();
            const viewmodel = await firstValueFrom(response);

            expect(viewmodel).toBe(model);
            expect(httpClientSpy.get).toHaveBeenCalledWith('https://web.dndgen.com/api/v1/roll/viewmodel');
        });
    
        it('gets a roll', async () => {
            httpClientSpy.get.mockReturnValue(of(42));

            const response = rollService.getRoll(9266, 90210);
            const roll = await firstValueFrom(response);

            expect(roll).toBe(42);
            expect(httpClientSpy.get).toHaveBeenCalledWith('https://roll.dndgen.com/api/v2/9266/d/90210/roll');
        });
    
        it('validates a valid roll', async () => {
            httpClientSpy.get.mockReturnValue(of(true));

            const response = rollService.validateRoll(9266, 90210);
            const validity = await firstValueFrom(response);

            expect(validity).toBe(true);
            expect(httpClientSpy.get).toHaveBeenCalledWith('https://roll.dndgen.com/api/v2/9266/d/90210/validate');
        });
    
        it('validates an invalid roll', async () => {
            httpClientSpy.get.mockReturnValue(of(false));

            const response = rollService.validateRoll(9266, 90210);
            const validity = await firstValueFrom(response);

            expect(validity).toBe(false);
            expect(httpClientSpy.get).toHaveBeenCalledWith('https://roll.dndgen.com/api/v2/9266/d/90210/validate');
        });
    
        it('gets an expression roll', async () => {
            httpClientSpy.get.mockReturnValue(of(42));
            let params = new HttpParams().set('expression', "my expression");

            const response = rollService.getExpressionRoll("my expression");
            const roll = await firstValueFrom(response);

            expect(roll).toBe(42);
            expect(httpClientSpy.get).toHaveBeenCalledWith(
                'https://roll.dndgen.com/api/v2/expression/roll',
                { params: params });
        });
    
        it('validates a valid expression', async () => {
            httpClientSpy.get.mockReturnValue(of(true));
            let params = new HttpParams().set('expression', "my expression");

            const response = rollService.validateExpression("my expression");
            const validity = await firstValueFrom(response);

            expect(validity).toBe(true);
            expect(httpClientSpy.get).toHaveBeenCalledWith(
                'https://roll.dndgen.com/api/v2/expression/validate',
                { params: params });
        });
    
        it('validates an invalid expression', async () => {
            httpClientSpy.get.mockReturnValue(of(false));
            let params = new HttpParams().set('expression', "my expression");

            const response = rollService.validateExpression("my expression");
            const validity = await firstValueFrom(response);

            expect(validity).toBe(false);
            expect(httpClientSpy.get).toHaveBeenCalledWith(
                'https://roll.dndgen.com/api/v2/expression/validate',
                { params: params });
        });
    });
});