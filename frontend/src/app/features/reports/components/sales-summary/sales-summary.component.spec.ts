import { ComponentFixture, TestBed } from '@angular/core/testing';
import { SalesSummaryComponent } from './sales-summary.component';

describe('SalesSummaryComponent', () => {
  let fixture: ComponentFixture<SalesSummaryComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [SalesSummaryComponent],
    }).compileComponents();

    fixture = TestBed.createComponent(SalesSummaryComponent);
    fixture.componentRef.setInput('totalCount', 14);
    fixture.componentRef.setInput('filteredCount', 8);
    fixture.componentRef.setInput('totalDeclared', 366667);
    fixture.componentRef.setInput('searchTerm', 'bogot');
    fixture.detectChanges();
  });

  it('renderiza totales KPI y criterio de búsqueda activo', () => {
    const text = (fixture.nativeElement as HTMLElement).textContent ?? '';
    expect(text).toContain('14');
    expect(text).toContain('8 de 14');
    expect(text).toContain('bogot');
  });
});
