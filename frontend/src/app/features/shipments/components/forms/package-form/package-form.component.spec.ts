import { ComponentFixture, TestBed } from '@angular/core/testing';
import { LiquidationParametersConfig } from '../../../models/shipment.models';
import { PackageFormComponent } from './package-form.component';

const DEFAULT_PARAMS: LiquidationParametersConfig = {
  baseRate: 45000,
  baseWeightKg: 5,
  additionalKgRate: 2000,
  maxDeclaredValue: 1500000,
  maxVolumeM3: 1.2,
  vatPercentage: 19,
  declaredValueRanges: [
    { code: 'R1', minValue: 1, maxValue: 100000, surchargePercentage: 1.0 },
    { code: 'R2', minValue: 100001, maxValue: 500000, surchargePercentage: 1.5 },
    { code: 'R3', minValue: 500001, maxValue: 750000, surchargePercentage: 2.5 },
    { code: 'R4', minValue: 750001, maxValue: 1000000, surchargePercentage: 3.0 },
    { code: 'R5', minValue: 1000001, maxValue: 1500000, surchargePercentage: 4.0 },
  ],
};

describe('PackageFormComponent (HU-02 & HU-03)', () => {
  let fixture: ComponentFixture<PackageFormComponent>;
  let component: PackageFormComponent;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [PackageFormComponent],
    }).compileComponents();

    fixture = TestBed.createComponent(PackageFormComponent);
    component = fixture.componentInstance;
    fixture.componentRef.setInput('parameters', DEFAULT_PARAMS);
    fixture.detectChanges();
  });

  it('calcula exactamente los 3 escenarios oficiales de liquidación', () => {
    // Escenario 1: 4 kg, 0.4 x 0.3 x 0.2 m, $80.000 -> $54.085,50
    component.form.setValue({
      lengthM: '0.4',
      widthM: '0.3',
      heightM: '0.2',
      weightKg: '4',
      declaredValue: '80000',
    });
    expect(component.volumeM3()).toBe(0.024);
    expect(component.liquidationPreview()?.totalAmount).toBe(54085.5);

    // Escenario 2: 8 kg, 0.5 x 0.5 x 0.4 m, $600.000 -> $62.207,25
    component.form.setValue({
      lengthM: '0.5',
      widthM: '0.5',
      heightM: '0.4',
      weightKg: '8',
      declaredValue: '600000',
    });
    expect(component.volumeM3()).toBe(0.1);
    expect(component.liquidationPreview()?.totalAmount).toBe(62207.25);

    // Escenario 3: 15 kg, 1.0 x 1.0 x 1.0 m, $1.200.000 -> $80.444,00
    component.form.setValue({
      lengthM: '1.0',
      widthM: '1.0',
      heightM: '1.0',
      weightKg: '15',
      declaredValue: '1200000',
    });
    expect(component.volumeM3()).toBe(1.0);
    expect(component.liquidationPreview()?.totalAmount).toBe(80444);
  });

  it('bloquea la pre-liquidación si el volumen supera 1.2 m³ (1.5 x 1.0 x 0.9 = 1.35 m³)', () => {
    component.form.setValue({
      lengthM: '1.5',
      widthM: '1.0',
      heightM: '0.9',
      weightKg: '4',
      declaredValue: '80000',
    });

    expect(component.volumeM3()).toBe(1.35);
    expect(component.exceedsVolumeLimit()).toBe(true);
    expect(component.liquidationPreview()).toBeNull();
  });

  it('bloquea la pre-liquidación si el valor declarado supera $1.500.000', () => {
    component.form.setValue({
      lengthM: '0.4',
      widthM: '0.3',
      heightM: '0.2',
      weightKg: '4',
      declaredValue: '1500001',
    });

    expect(component.exceedsDeclaredValueLimit()).toBe(true);
    expect(component.liquidationPreview()).toBeNull();
  });
});
