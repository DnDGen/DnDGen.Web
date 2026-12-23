import { describe, it, expect, beforeEach, vi } from 'vitest';
import { CharacterService } from './character.service'
import { HttpClient, HttpParams } from '@angular/common/http';
import { firstValueFrom } from 'rxjs';
import '@angular/compiler';
import { TestBed } from '@angular/core/testing';
import { CharacterGenViewModel } from '../models/charactergen-view-model.model';
import { Character } from '../models/character.model';
import { TestHelper } from '../../test-helper';

describe('Character Service', () => {
    describe('integration', () => {
        let characterService: CharacterService;
    
        beforeEach(async () => {
            await TestHelper.configureTestBed();
        
            characterService = TestBed.inject(CharacterService);
        });

        it('gets the character view model', async () => {
            const response = characterService.getViewModel();
            const viewmodel = await firstValueFrom(response);

            expect(viewmodel).toBeTruthy();
            expect(viewmodel.alignmentRandomizerTypes.length).toBe(12);
            expect(viewmodel.alignments.length).toBe(9);
            expect(viewmodel.classNameRandomizerTypes.length).toBe(9);
            expect(viewmodel.classNames.length).toBe(16);
            expect(viewmodel.levelRandomizerTypes.length).toBe(6);
            expect(viewmodel.baseRaceRandomizerTypes.length).toBe(7);
            expect(viewmodel.baseRaces.length).toBe(71);
            expect(viewmodel.metaraceRandomizerTypes.length).toBe(6);
            expect(viewmodel.metaraces.length).toBe(13);

            //INFO: This allows us to bridge the deployment gap
            // expect(viewmodel.abilitiesRandomizerTypes.length).toEqual(8);
            expect([8, 9]).toContain(viewmodel.abilitiesRandomizerTypes.length);
        });
    
        it('generates character', async () => {
            const response = characterService
                .generate(
                    'Any',
                    '',
                    'Any Player',
                    '',
                    'Any',
                    0,
                    'Any Base',
                    '',
                    'Any Meta',
                    false,
                    '',
                    'Best of four',
                    0,
                    0,
                    0,
                    0,
                    0,
                    0,
                    true);
            const character = await firstValueFrom(response);

            expect(character).toBeTruthy();
            expect(character.summary).toBeTruthy();
        });
    
        it('BUG - generates character with skills', async () => {
            const response = characterService
                .generate(
                    'Any',
                    '',
                    'Any Player',
                    '',
                    'Low',
                    0,
                    'Any Base',
                    '',
                    'Any Meta',
                    false,
                    '',
                    'Best of four',
                    0,
                    0,
                    0,
                    0,
                    0,
                    0,
                    true);
            const character = await firstValueFrom(response);

            expect(character).toBeTruthy();
            expect(character.summary).toBeTruthy();

            expect(character.skills.length).toBeTruthy();

            let foundClassSkill = false;

            for(let i = 0; i < character.skills.length; i++) {
                expect(character.skills[i].name).toBeTruthy();
                foundClassSkill ||= character.skills[i].classSkill;
            }

            expect(foundClassSkill).toBe(true);
        });
    
        it('BUG - generates character with correct known spell sources', async () => {
            const response = characterService
                .generate(
                    'Any',
                    '',
                    'set',
                    'cleric',
                    'medium',
                    0,
                    'Any Base',
                    '',
                    'Any Meta',
                    false,
                    '',
                    'heroic',
                    0,
                    0,
                    0,
                    0,
                    0,
                    0,
                    true);
            const character = await firstValueFrom(response);

            expect(character).toBeTruthy();
            expect(character.summary).toBeTruthy();

            expect(character.magic.knownSpells.length).toBeTruthy();
            expect(character.magic.knownSpells[0].name).toBeTruthy();
            expect(character.magic.knownSpells[0].metamagic.length).toBeFalsy();

            let keys = Object.keys(character.magic.knownSpells[0].sources);
            expect(keys.length).toBeTruthy();
            expect(character.magic.knownSpells[0].sources[keys[0]]).toBeGreaterThanOrEqual(0);
        });
    
        it('BUG - generates character with correct prepared spell sources', async () => {
            const response = characterService
                .generate(
                    'Any',
                    '',
                    'set',
                    'cleric',
                    'medium',
                    0,
                    'Any Base',
                    '',
                    'Any Meta',
                    false,
                    '',
                    'heroic',
                    0,
                    0,
                    0,
                    0,
                    0,
                    0,
                    true);
            const character = await firstValueFrom(response);

            expect(character).toBeTruthy();
            expect(character.summary).toBeTruthy();

            expect(character.magic.preparedSpells.length).toBeTruthy();
            expect(character.magic.preparedSpells[0].name).toBeTruthy();
            expect(character.magic.preparedSpells[0].metamagic.length).toBeFalsy();

            let keys = Object.keys(character.magic.preparedSpells[0].sources);
            expect(keys.length).toBeTruthy();
            expect(character.magic.preparedSpells[0].sources[keys[0]]).toBeGreaterThanOrEqual(0);
        });
    
        it('BUG - generates character with weapon summaries', async () => {
            const response = characterService
                .generate(
                    'Any',
                    '',
                    'Any Player',
                    '',
                    'Any',
                    0,
                    'Any Base',
                    '',
                    'Any Meta',
                    false,
                    '',
                    'Best of four',
                    0,
                    0,
                    0,
                    0,
                    0,
                    0,
                    true);
            const character = await firstValueFrom(response);

            expect(character).toBeTruthy();
            expect(character.summary).toBeTruthy();
            expect(character.equipment.primaryHand).toBeTruthy();
            expect(character.equipment.primaryHand?.damageSummary || character.equipment.primaryHand?.damageDescription).toBeTruthy();
        });
    
        it('generates character with set values', async () => {
            const response = characterService
                .generate(
                    'Set',
                    'Neutral Good',
                    'Set',
                    'Fighter',
                    'Set',
                    9,
                    'Set',
                    'Half-Orc',
                    'Set',
                    false,
                    'Ghost',
                    'Set',
                    26,
                    6,
                    9,
                    21,
                    4,
                    2,
                    true);
            const character = await firstValueFrom(response);

            expect(character).toBeTruthy();
            expect(character.summary).toBeTruthy();
        });
    
        it('validates a valid character', async () => {
            const response = characterService
                .validate(
                    'Set',
                    'Neutral Good',
                    'Set',
                    'Fighter',
                    'Set',
                    9,
                    'Set',
                    'Half-Orc',
                    'Set',
                    false,
                    'Ghost');
            const validity = await firstValueFrom(response);

            expect(validity).toBe(true);
        });
    
        it('validates an invalid character - bad alignment randomizer', async () => {
            const response = characterService
                .validate(
                    'Invalid',
                    'Neutral Good',
                    'Set',
                    'Fighter',
                    'Set',
                    9,
                    'Set',
                    'Half-Orc',
                    'Set',
                    false,
                    'Ghost');
            const validity = await firstValueFrom(response);

            expect(validity).toBe(false);
        });
    
        it('validates an invalid character - bad alignment', async () => {
            const response = characterService
                .validate(
                    'Set',
                    'Bad Alignment',
                    'Set',
                    'Fighter',
                    'Set',
                    9,
                    'Set',
                    'Half-Orc',
                    'Set',
                    false,
                    'Ghost');
            const validity = await firstValueFrom(response);

            expect(validity).toBe(false);
        });
    
        it('validates an invalid character - bad class name randomizer', async () => {
            const response = characterService
                .validate(
                    'Set',
                    'Neutral Good',
                    'Bad',
                    'Fighter',
                    'Set',
                    9,
                    'Set',
                    'Half-Orc',
                    'Set',
                    false,
                    'Ghost');
            const validity = await firstValueFrom(response);

            expect(validity).toBe(false);
        });
    
        it('validates an invalid character - bad class name', async () => {
            const response = characterService
                .validate(
                    'Set',
                    'Neutral Good',
                    'Set',
                    'Bad Class Name',
                    'Set',
                    9,
                    'Set',
                    'Half-Orc',
                    'Set',
                    false,
                    'Ghost');
            const validity = await firstValueFrom(response);

            expect(validity).toBe(false);
        });
    
        it('validates an invalid character - bad level randomizer', async () => {
            const response = characterService
                .validate(
                    'Set',
                    'Neutral Good',
                    'Set',
                    'Fighter',
                    'Bad',
                    9,
                    'Set',
                    'Half-Orc',
                    'Set',
                    false,
                    'Ghost');
            const validity = await firstValueFrom(response);

            expect(validity).toBe(false);
        });
    
        it('validates an invalid character - bad level', async () => {
            const response = characterService
                .validate(
                    'Set',
                    'Neutral Good',
                    'Set',
                    'Fighter',
                    'Set',
                    92,
                    'Set',
                    'Half-Orc',
                    'Set',
                    false,
                    'Ghost');
            const validity = await firstValueFrom(response);

            expect(validity).toBe(false);
        });
    
        it('BUG - validates an invalid character - level too high', async () => {
            const response = characterService
                .validate(
                    'Any',
                    'Neutral Good',
                    'Any Player',
                    'Fighter',
                    'Set',
                    21,
                    'Any Base',
                    'Half-Orc',
                    'Any Meta',
                    false,
                    'Ghost');
            const validity = await firstValueFrom(response);

            expect(validity).toBe(false);
        });
    
        it('BUG - validates an valid character - level at max', async () => {
            const response = characterService
                .validate(
                    'Set',
                    'Neutral Good',
                    'Set',
                    'Fighter',
                    'Set',
                    20,
                    'Set',
                    'Half-Orc',
                    'Set',
                    false,
                    'Ghost');
            const validity = await firstValueFrom(response);

            expect(validity).toBe(true);
        });
    
        it('BUG - validates an invalid character - Good Lich', async () => {
            const response = characterService
                .validate(
                    'Good',
                    'Neutral Good',
                    'Any Player',
                    'Fighter',
                    'Any',
                    1,
                    'Any Base',
                    'Aasimar',
                    'Set',
                    false,
                    'Lich');
            const validity = await firstValueFrom(response);

            expect(validity).toBe(false);
        });
    
        it('BUG - validates an valid character - Evil Lich', async () => {
            const response = characterService
                .validate(
                    'Evil',
                    'Neutral Good',
                    'Any Player',
                    'Fighter',
                    'Any',
                    1,
                    'Any Base',
                    'Aasimar',
                    'Set',
                    false,
                    'Lich');
            const validity = await firstValueFrom(response);

            expect(validity).toBe(true);
        });
    
        it('validates an invalid character - bad base race randomizer', async () => {
            const response = characterService
                .validate(
                    'Set',
                    'Neutral Good',
                    'Set',
                    'Fighter',
                    'Set',
                    9,
                    'Bad',
                    'Half-Orc',
                    'Set',
                    false,
                    'Ghost');
            const validity = await firstValueFrom(response);

            expect(validity).toBe(false);
        });
    
        it('validates an invalid character - bad base race', async () => {
            const response = characterService
                .validate(
                    'Set',
                    'Neutral Good',
                    'Set',
                    'Fighter',
                    'Set',
                    9,
                    'Set',
                    'Bad Race',
                    'Set',
                    false,
                    'Ghost');
            const validity = await firstValueFrom(response);

            expect(validity).toBe(false);
        });
    
        it('validates an invalid character - bad metarace randomizer', async () => {
            const response = characterService
                .validate(
                    'Set',
                    'Neutral Good',
                    'Set',
                    'Fighter',
                    'Set',
                    9,
                    'Set',
                    'Half-Orc',
                    'Bad',
                    false,
                    'Ghost');
            const validity = await firstValueFrom(response);

            expect(validity).toBe(false);
        });
    
        it('validates an invalid character - bad metarace', async () => {
            const response = characterService
                .validate(
                    'Set',
                    'Neutral Good',
                    'Set',
                    'Fighter',
                    'Set',
                    9,
                    'Set',
                    'Half-Orc',
                    'Set',
                    false,
                    'Bad Metarace');
            const validity = await firstValueFrom(response);

            expect(validity).toBe(false);
        });
    
        it('validates an invalid character - bad combo', async () => {
            const response = characterService
                .validate(
                    'Set',
                    'Neutral Good',
                    'Set',
                    'Fighter',
                    'Set',
                    9,
                    'Set',
                    'Half-Orc',
                    'Set',
                    false,
                    'Vampire');
            const validity = await firstValueFrom(response);

            expect(validity).toBe(false);
        });
    });
});