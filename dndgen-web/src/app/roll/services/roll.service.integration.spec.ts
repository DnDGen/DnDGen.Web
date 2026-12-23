import { describe, it, expect, beforeEach, vi } from 'vitest';
import { RollService } from './roll.service'
import { HttpClient, HttpParams } from '@angular/common/http';
import { firstValueFrom } from 'rxjs';
import '@angular/compiler';
import { TestBed } from '@angular/core/testing';
import { RollGenViewModel } from '../models/rollgen-view-model.model';
import { TestHelper } from '../../test-helper';

describe('Roll Service', () => {
    describe('integration', () => {
        let rollService: RollService;
    
        beforeEach(async () => {
            await TestHelper.configureTestBed();
        
            rollService = TestBed.inject(RollService);
        });

        it('gets the roll view model', async () => {
            const response = rollService.getViewModel();
            const viewmodel = await firstValueFrom(response);

            expect(viewmodel).toBeDefined();
            expect(viewmodel.quantityLimit_Lower).toBe(1);
            expect(viewmodel.quantityLimit_Upper).toBe(10000);
            expect(viewmodel.dieLimit_Lower).toBe(1);
            expect(viewmodel.dieLimit_Upper).toBe(10000);
        });
    
        it('gets a roll', async () => {
            const response = rollService.getRoll(9266, 42);
            const roll = await firstValueFrom(response);

            expect(roll).toBeGreaterThanOrEqual(9266);
            expect(roll).toBeLessThanOrEqual(9266 * 42);
        });
    
        it('validates a valid roll', async () => {
            const response = rollService.validateRoll(9266, 42);
            const validity = await firstValueFrom(response);

            expect(validity).toBe(true);
        });
    
        it('validates an invalid roll', async () => {
            const response = rollService.validateRoll(9266, 90210);
            const validity = await firstValueFrom(response);

            expect(validity).toBe(false);
        });
    
        it('gets an expression roll', async () => {
            const response = rollService.getExpressionRoll("3d6t1");
            const roll = await firstValueFrom(response);

            expect(roll).toBeGreaterThanOrEqual(6);
            expect(roll).toBeLessThanOrEqual(18);
        });
    
        it('validates a valid expression', async () => {
            const response = rollService.validateExpression("3d6t1");
            const validity = await firstValueFrom(response);

            expect(validity).toBe(true);
        });
    
        it('validates an invalid expression', async () => {
            const response = rollService.validateExpression("invalid expression");
            const validity = await firstValueFrom(response);

            expect(validity).toBe(false);
        });
    });
});