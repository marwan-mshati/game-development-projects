#include "Shield.h"
#include "TheCharacter.h" 

AShield::AShield()
{
	PrimaryActorTick.bCanEverTick = true;
}

void AShield::BeginPlay()
{
	Super::BeginPlay();
}

void AShield::Tick(float DeltaTime)
{
	Super::Tick(DeltaTime);
}

void AShield::OnOverlap(UPrimitiveComponent* OverlappedComp, AActor* OtherActor,
	UPrimitiveComponent* OtherComp, int32 BodyIndex,
	bool bFromSweep, const FHitResult& Sweep)
{
	if (ATheCharacter* Player = Cast<ATheCharacter>(OtherActor))
	{
		Player->StartShield();
		Destroy();
	}
}
