
#include "FrenzyAttack.h"
#include "TheCharacter.h"
#include "Components/PrimitiveComponent.h"

AFrenzyAttack::AFrenzyAttack()
{
	PrimaryActorTick.bCanEverTick = true;
}

void AFrenzyAttack::BeginPlay()
{
	Super::BeginPlay();
}

void AFrenzyAttack::Tick(float DeltaTime)
{
	Super::Tick(DeltaTime);
}

void AFrenzyAttack::OnOverlap(UPrimitiveComponent* OverlappedComp, AActor* OtherActor,
	UPrimitiveComponent* OtherComp, int32 BodyIndex,
	bool bFromSweep, const FHitResult& Sweep)
{
	if (ATheCharacter* Player = Cast<ATheCharacter>(OtherActor))
	{
		Player->AttackDamage += 10.0f;
		UE_LOG(LogTemp, Warning, TEXT("Player's new attack damage: %f"), Player->AttackDamage);
		GEngine->AddOnScreenDebugMessage(-1, 5.f, FColor::Yellow, FString::Printf(TEXT("AttackDamage: %f"), Player->AttackDamage));
		Destroy();
	}
}
