#pragma once

#include "CoreMinimal.h"
#include "MainPickupActor.h"
#include "FrenzyAttack.generated.h"

UCLASS()
class ASSGINMENT_1_UNREAL_API AFrenzyAttack : public AMainPickupActor
{
	GENERATED_BODY()

public:
	AFrenzyAttack();

protected:
	virtual void BeginPlay() override;

public:
	virtual void Tick(float DeltaTime) override;

	virtual void OnOverlap(
		UPrimitiveComponent* OverlappedComp,
		AActor* OtherActor,
		UPrimitiveComponent* OtherComp,
		int32 BodyIndex,
		bool bFromSweep,
		const FHitResult& Sweep) override;
};
