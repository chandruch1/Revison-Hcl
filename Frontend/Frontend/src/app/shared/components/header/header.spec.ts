import { ComponentFixture, TestBed } from '@angular/core/testing';
import { Header } from './header';

describe('Header', () => {
  let fixture: ComponentFixture<Header>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [Header]
    }).compileComponents();

    fixture = TestBed.createComponent(Header);
    fixture.detectChanges();
  });

  it('should create the header', () => {
    expect(fixture.componentInstance).toBeTruthy();
  });

  it('should display the store name', () => {
    const element = fixture.nativeElement as HTMLElement;

    expect(element.textContent).toContain('E-Commerce Store');
  });
});