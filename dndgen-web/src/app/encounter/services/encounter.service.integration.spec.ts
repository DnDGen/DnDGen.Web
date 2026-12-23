import { describe, it, expect, beforeEach, vi } from 'vitest';
import { EncounterService } from './encounter.service'
import { HttpClient, HttpParams } from '@angular/common/http';
import { firstValueFrom } from 'rxjs';
import '@angular/compiler';
import { TestBed } from '@angular/core/testing';
import { EncounterGenViewModel } from '../models/encountergen-view-model.model';
import { EncounterDefaults } from '../models/encounter-defaults.model';
import { Encounter } from '../models/encounter.model';
import { TestHelper } from '../../test-helper';

describe('Encounter Service', () => {
    describe('integration', () => {
        let encounterService: EncounterService;
    
        beforeEach(async () => {
            await TestHelper.configureTestBed();
        
            encounterService = TestBed.inject(EncounterService);
        });

        it('gets the encounter view model', async () => {
            const response = encounterService.getViewModel();
            const viewmodel = await firstValueFrom(response);

            expect(viewmodel).toBeTruthy();
            expect(viewmodel.environments.length).toBe(9);
            expect(viewmodel.temperatures.length).toBe(3);
            expect(viewmodel.timesOfDay.length).toBe(2);
            expect(viewmodel.creatureTypes.length).toBe(15);
            expect(viewmodel.defaults.environment).toBe('Plains');
            expect(viewmodel.defaults.temperature).toBe('Temperate');
            expect(viewmodel.defaults.timeOfDay).toBe('Day');
            expect(viewmodel.defaults.level).toBe(1);
            expect(viewmodel.defaults.allowAquatic).toBe(false);
            expect(viewmodel.defaults.allowUnderground).toBe(false);
        });
    
        it('generates default encounter', async () => {
            const response = encounterService
                .generate(
                    'Plains',
                    'Temperate',
                    'Day',
                    1,
                    [],
                    false,
                    false,
                );
            const encounter = await firstValueFrom(response);

            expect(encounter).toBeTruthy();
            expect(encounter.description).toBeTruthy();
        });
    
        it('generates non-default encounter', async () => {
            const response = encounterService
                .generate(
                    'Mountain',
                    'Cold',
                    'Night',
                    9,
                    ['Undead', 'Giant', 'Dragon', 'Humanoid'],
                    true,
                    true);
            const encounter = await firstValueFrom(response);

            expect(encounter).toBeTruthy();
            expect(encounter.description).toBeTruthy();
        });
    
        it('validates a valid encounter', async () => {
            const response = encounterService
                .validate(
                    'Mountain',
                    'Cold',
                    'Night',
                    9,
                    ['Undead', 'Giant', 'Dragon', 'Humanoid'],
                    true,
                    true);
            const validity = await firstValueFrom(response);

            expect(validity).toBe(true);
        });
    
        it('validates an invalid encounter - empty environment', async () => {
            const response = encounterService
                .validate(
                    '',
                    'Cold',
                    'Night',
                    9,
                    ['Undead', 'Giant', 'Dragon', 'Humanoid'],
                    true,
                    true);
            const validity = await firstValueFrom(response);

            expect(validity).toBe(false);
        });
    
        it('validates an invalid encounter - bad environment', async () => {
            const response = encounterService
                .validate(
                    'BadEnvironment',
                    'Cold',
                    'Night',
                    9,
                    ['Undead', 'Giant', 'Dragon', 'Humanoid'],
                    true,
                    true);
            const validity = await firstValueFrom(response);

            expect(validity).toBe(false);
        });
    
        it('validates an invalid encounter - empty temperature', async () => {
            const response = encounterService
                .validate(
                    'Mountain',
                    '',
                    'Night',
                    9,
                    ['Undead', 'Giant', 'Dragon', 'Humanoid'],
                    true,
                    true);
            const validity = await firstValueFrom(response);

            expect(validity).toBe(false);
        });
    
        it('validates an invalid encounter - bad temperature', async () => {
            const response = encounterService
                .validate(
                    'Mountain',
                    'BadTemp',
                    'Night',
                    9,
                    ['Undead', 'Giant', 'Dragon', 'Humanoid'],
                    true,
                    true);
            const validity = await firstValueFrom(response);

            expect(validity).toBe(false);
        });
    
        it('validates an invalid encounter - empty time of day', async () => {
            const response = encounterService
                .validate(
                    'Mountain',
                    'Cold',
                    '',
                    9,
                    ['Undead', 'Giant', 'Dragon', 'Humanoid'],
                    true,
                    true);
            const validity = await firstValueFrom(response);

            expect(validity).toBe(false);
        });
    
        it('validates an invalid encounter - bad time of day', async () => {
            const response = encounterService
                .validate(
                    'Mountain',
                    'Cold',
                    'BadTime',
                    9,
                    ['Undead', 'Giant', 'Dragon', 'Humanoid'],
                    true,
                    true);
            const validity = await firstValueFrom(response);

            expect(validity).toBe(false);
        });
    
        it('validates an invalid encounter - level too low', async () => {
            const response = encounterService
                .validate(
                    'Mountain',
                    'Cold',
                    'Night',
                    0,
                    ['Undead', 'Giant', 'Dragon', 'Humanoid'],
                    true,
                    true);
            const validity = await firstValueFrom(response);

            expect(validity).toBe(false);
        });
    
        it('validates an invalid encounter - level too high', async () => {
            const response = encounterService
                .validate(
                    'Mountain',
                    'Cold',
                    'Night',
                    100,
                    ['Undead', 'Giant', 'Dragon', 'Humanoid'],
                    true,
                    true);
            const validity = await firstValueFrom(response);

            expect(validity).toBe(false);
        });
    
        it('validates a valid encounter - empty filter', async () => {
            const response = encounterService
                .validate(
                    'Mountain',
                    'Cold',
                    'Night',
                    9,
                    ['Undead', '', 'Dragon', 'Humanoid'],
                    true,
                    true);
            const validity = await firstValueFrom(response);

            expect(validity).toBe(true);
        });
    
        it('BUG - validates a valid encounter - oozes', async () => {
            const response = encounterService
                .validate(
                    'Plains',
                    'Temperate',
                    'Day',
                    7,
                    ['Ooze'],
                    false,
                    true);
            const validity = await firstValueFrom(response);

            expect(validity).toBe(true);
        });
    
        it('validates a valid encounter - bad filter', async () => {
            const response = encounterService
                .validate(
                    'Mountain',
                    'Cold',
                    'Night',
                    9,
                    ['Undead', 'Bad Filter', 'Dragon', 'Humanoid'],
                    true,
                    true);
            const validity = await firstValueFrom(response);

            expect(validity).toBe(true);
        });
    
        it('validates an invalid encounter - bad combo', async () => {
            const response = encounterService
                .validate(
                    'Mountain',
                    'Cold',
                    'Day',
                    9,
                    ['Plant', 'Ooze'],
                    false,
                    false);
            const validity = await firstValueFrom(response);

            expect(validity).toBe(false);
        });
    
        it('validates an invalid encounter - bad combo and empty filter', async () => {
            const response = encounterService
                .validate(
                    'Mountain',
                    'Cold',
                    'Day',
                    9,
                    ['Plant', '', 'Ooze'],
                    false,
                    false);
            const validity = await firstValueFrom(response);

            expect(validity).toBe(false);
        });
    
        it('validates an invalid encounter - bad combo and bad filter', async () => {
            const response = encounterService
                .validate(
                    'Mountain',
                    'Cold',
                    'Day',
                    9,
                    ['Plant', 'Bad Filter', 'Ooze'],
                    false,
                    false);
            const validity = await firstValueFrom(response);

            expect(validity).toBe(false);
        });
    });
});