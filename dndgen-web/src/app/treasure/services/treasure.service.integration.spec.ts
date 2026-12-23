import { describe, it, expect, beforeEach, vi } from 'vitest';
import { TreasureService } from './treasure.service'
import { HttpClient, HttpParams } from '@angular/common/http';
import { firstValueFrom } from 'rxjs';
import '@angular/compiler';
import { TestBed } from '@angular/core/testing';
import { TreasureGenViewModel } from '../models/treasuregen-view-model.model';
import { ItemTypeViewModel } from '../models/item-type-view-model.model';
import { Treasure } from '../models/treasure.model';
import { Coin } from '../models/coin.model';
import { Good } from '../models/good.model';
import { Item } from '../models/item.model';
import { Weapon } from '../models/weapon.model';
import { Armor } from '../models/armor.model';
import { Magic } from '../models/magic.model';
import { TestHelper } from '../../test-helper';

describe('Treasure Service', () => {
    describe('integration', () => {
        let treasureService: TreasureService;
    
        beforeEach(async () => {
            await TestHelper.configureTestBed();
        
            treasureService = TestBed.inject(TreasureService);
        });

        it('gets the treasure view model', async () => {
            const response = treasureService.getViewModel();
            const viewmodel = await firstValueFrom(response);

            expect(viewmodel).toBeTruthy();
            expect(viewmodel.treasureTypes.length).toBe(4);
            expect(viewmodel.powers.length).toBe(4);
            expect(viewmodel.maxTreasureLevel).toBe(100);
            expect(viewmodel.itemTypeViewModels.length).toBe(11);
            expect(viewmodel.itemNames).toBeTruthy();
            expect(Object.keys(viewmodel.itemNames).length).toBe(11);
            expect(Object.keys(viewmodel.itemNames)).toEqual([
                'AlchemicalItem',
                'Armor',
                'Potion',
                'Ring',
                'Rod',
                'Scroll',
                'Staff',
                'Tool',
                'Wand',
                'Weapon',
                'WondrousItem',
            ]);

            for(var i = 0; i < viewmodel.itemTypeViewModels.length; i++) {
                const itemType = viewmodel.itemTypeViewModels[i].itemType;
                const names = viewmodel.itemNames[itemType];
                expect(names).toBeDefined();
                expect(names?.length).toBeGreaterThanOrEqual(1);
            }
        });
    
        it('gets treasure', async () => {
            const response = treasureService.getTreasure('treasure', 21);
            const treasure = await firstValueFrom(response);

            expect(treasure).toBeTruthy();
            expect(treasure.isAny).toBe(true);
            expect(treasure.items.length).toBeGreaterThanOrEqual(1);
        });
    
        it('validates a valid treasure', async () => {
            const response = treasureService.validateTreasure('coin', 9);
            const validity = await firstValueFrom(response);

            expect(validity).toBe(true);
        });
    
        it('validates an invalid treasure - treasure type', async () => {
            const response = treasureService.validateTreasure('stuff', 2);
            const validity = await firstValueFrom(response);

            expect(validity).toBe(false);
        });
    
        it('validates an invalid treasure - level', async () => {
            const response = treasureService.validateTreasure('treasure', 0);
            const validity = await firstValueFrom(response);

            expect(validity).toBe(false);
        });
    
        it('gets an item', async () => {
            const response = treasureService.getItem('ring', 'minor', '');
            const item = await firstValueFrom(response);

            expect(item).toBeTruthy();
            expect(item.name).toBeTruthy();
            expect(item.canBeUsedAsWeaponOrArmor).toBe(false);
        });
    
        it('gets an item with name', async () => {
            const response = treasureService.getItem('wondrousitem', 'medium', 'bracers of armor');
            const item = await firstValueFrom(response);

            expect(item).toBeTruthy();
            expect(item.name).toEqual('Bracers of Armor');
            expect(item.canBeUsedAsWeaponOrArmor).toBe(false);
        });
    
        it('BUG - gets an item summary', async () => {
            const response = treasureService.getItem('wand', 'major', '');
            const item = await firstValueFrom(response);

            expect(item).toBeTruthy();
            expect(item.summary).toBeTruthy();
            expect(item.canBeUsedAsWeaponOrArmor).toBe(false);
        });
    
        it('BUG - gets armor', async () => {
            const response = treasureService.getItem('armor', 'major', '');
            const item = await firstValueFrom(response);

            expect(item).toBeDefined();
            expect(item).not.toBeNull();
            expect(item.name).toBeTruthy();
            expect(item.itemType).toBe('Armor');
            expect(item.canBeUsedAsWeaponOrArmor).toBe(true);

            const armor = item as Armor;
            expect(armor.size).toBeTruthy();
            //Can't assert positive, because some cursed armors will be negative
            expect(armor.totalArmorBonus).not.toBe(0);
        });
    
        it('BUG - gets weapon', async () => {
            const response = treasureService.getItem('weapon', 'mundane', '');
            const item = await firstValueFrom(response);

            expect(item).toBeDefined();
            expect(item).not.toBeNull();
            expect(item.name).toBeTruthy();
            expect(item.itemType).toBe('Weapon');
            expect(item.canBeUsedAsWeaponOrArmor).toBe(true);

            const weapon = item as Weapon;
            expect(weapon.canBeUsedAsWeaponOrArmor).toBe(true);
            expect(weapon.size).toBeTruthy();
            expect(weapon.damageSummary).toBeTruthy();
            expect(weapon.criticalDamageSummary).toBeTruthy();
            expect(weapon.threatRangeSummary).toBeTruthy();
        });
    
        it('BUG - gets weapon with summaries', async () => {
            const response = treasureService.getItem('weapon', 'mundane', 'longsword');
            const item = await firstValueFrom(response);

            expect(item).toBeDefined();
            expect(item).not.toBeNull();
            expect(item.name).toBeTruthy();
            expect(item.itemType).toBe('Weapon');
            expect(item.canBeUsedAsWeaponOrArmor).toBe(true);

            const weapon = item as Weapon;
            expect(weapon.canBeUsedAsWeaponOrArmor).toBe(true);
            expect(weapon.size).toBeTruthy();
            expect(weapon.damageSummary).toBeTruthy();
            expect(weapon.criticalDamageSummary).toBeTruthy();
            expect(weapon.secondaryDamageSummary).toBeFalsy();
            expect(weapon.secondaryCriticalDamageSummary).toBeFalsy();
            expect(weapon.threatRangeSummary).toBeTruthy();
        });
    
        it('BUG - gets double weapon with summaries', async () => {
            const response = treasureService.getItem('weapon', 'mundane', 'two-bladed sword');
            const item = await firstValueFrom(response);

            expect(item).toBeDefined();
            expect(item).not.toBeNull();
            expect(item.name).toBeTruthy();
            expect(item.itemType).toBe('Weapon');
            expect(item.canBeUsedAsWeaponOrArmor).toBe(true);

            const weapon = item as Weapon;
            expect(weapon.canBeUsedAsWeaponOrArmor).toBe(true);
            expect(weapon.size).toBeTruthy();
            expect(weapon.damageSummary).toBeTruthy();
            expect(weapon.criticalDamageSummary).toBeTruthy();
            expect(weapon.secondaryDamageSummary).toBeTruthy();
            expect(weapon.secondaryCriticalDamageSummary).toBeTruthy();
            expect(weapon.threatRangeSummary).toBeTruthy();
        });
    
        it('BUG - gets rod', async () => {
            const response = treasureService.getItem('rod', 'major', '');
            const item = await firstValueFrom(response);

            expect(item).toBeDefined();
            expect(item).not.toBeNull();
            expect(item.name).toBeTruthy();
            expect(item.itemType).toBe('Rod');
        });
    
        it('BUG - gets rod without weapon properties', async () => {
            const response = treasureService.getItem('rod', 'major', 'immovable rod');
            const item = await firstValueFrom(response);

            expect(item).toBeDefined();
            expect(item).not.toBeNull();
            expect(item.name).toBeTruthy();
            expect(item.itemType).toBe('Rod');
            expect(item.canBeUsedAsWeaponOrArmor).toBe(false);
        });
    
        it('BUG - gets rod with weapon properties', async () => {
            const response = treasureService.getItem('rod', 'major', 'rod of alertness');
            const item = await firstValueFrom(response);

            expect(item).toBeDefined();
            expect(item).not.toBeNull();
            expect(item.itemType).toBe('Rod');
            expect(item.canBeUsedAsWeaponOrArmor).toBe(true);

            const weapon = item as Weapon;
            expect(weapon.canBeUsedAsWeaponOrArmor).toBe(true);
            expect(weapon.size).toBeTruthy();
            expect(weapon.damageSummary).toBeTruthy();
            expect(weapon.criticalDamageSummary).toBeTruthy();
            expect(weapon.threatRangeSummary).toBeTruthy();
        });
    
        it('BUG - gets staff without weapon properties', async () => {
            const response = treasureService.getItem('staff', 'major', 'staff of defense');
            const item = await firstValueFrom(response);

            expect(item).toBeDefined();
            expect(item).not.toBeNull();
            expect(item.name).toBeTruthy();
            expect(item.itemType).toBe('Staff');
            expect(item.canBeUsedAsWeaponOrArmor).toBe(false);
        });

        it('BUG - gets staff with weapon properties', async () => {
            const response = treasureService.getItem('staff', 'major', 'staff of power');
            const item = await firstValueFrom(response);

            expect(item).toBeDefined();
            expect(item).not.toBeNull();
            expect(item.itemType).toBe('Staff');
            expect(item.canBeUsedAsWeaponOrArmor).toBe(true);

            const weapon = item as Weapon;
            expect(weapon.canBeUsedAsWeaponOrArmor).toBe(true);
            expect(weapon.size).toBeTruthy();
            expect(weapon.damageSummary).toBeTruthy();
            expect(weapon.criticalDamageSummary).toBeTruthy();
            expect(weapon.threatRangeSummary).toBeTruthy();
        });
    
        it('validates a valid item', async () => {
            const response = treasureService.validateItem('potion', 'medium', '');
            const validity = await firstValueFrom(response);

            expect(validity).toBe(true);
        });
    
        it('validates a valid item with name', async () => {
            const response = treasureService.validateItem('tool', 'mundane', 'spyglass');
            const validity = await firstValueFrom(response);

            expect(validity).toBe(true);
        });
    
        it('validates an invalid item - item type', async () => {
            const response = treasureService.validateItem('vehicle', 'minor', '');
            const validity = await firstValueFrom(response);

            expect(validity).toBe(false);
        });
    
        it('validates an invalid item - power', async () => {
            const response = treasureService.validateItem('weapon', 'super', '');
            const validity = await firstValueFrom(response);

            expect(validity).toBe(false);
        });
    
        it('validates an invalid item - name', async () => {
            const response = treasureService.validateItem('tool', 'mundane', 'hammer');
            const validity = await firstValueFrom(response);

            expect(validity).toBe(false);
        });
    
        it('validates an invalid item - bad combo', async () => {
            const response = treasureService.validateItem('alchemicalitem', 'minor', '');
            const validity = await firstValueFrom(response);

            expect(validity).toBe(false);
        });
    
        it('validates an invalid item - bad name combo', async () => {
            const response = treasureService.validateItem('alchemicalitem', 'mundane', 'longsword');
            const validity = await firstValueFrom(response);

            expect(validity).toBe(false);
        });
    });
});